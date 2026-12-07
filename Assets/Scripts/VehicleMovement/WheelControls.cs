using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WheelControls : MonoBehaviour
{
    public List<WheelCollider> wheelsRotateOnly;
    public List<WheelCollider> wheelsRotateAndSteer;
    private PathFinder pathFinder; // менеджер поворотов-хуетов
    public float steerAngle;//макс угол, не всегда нужно его вжимать
    public float speed;
    public float steeringSpeed;//скорость поворота колес ( чтобы не мерцало)
    public float brakeTorque;
    public float accelerationRate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pathFinder = GetComponent<PathFinder>();
    }

    // Update is called once per frame
    void Update()
    {


        if(Input.GetKey(KeyCode.Mouse1))

        {//включаем обратный ход


            //Debug.Log("Caught right click");
            foreach( var wheel in wheelsRotateAndSteer)
            {
                wheel.brakeTorque = 0;
                ApplyTorque(wheel,false);
                
            }

            foreach (var wheel in wheelsRotateOnly)
            {
                wheel.brakeTorque = 0;
                ApplyTorque(wheel, false);

            }

          
        }


        else 
        
        
        
        {


            foreach (var wheel in wheelsRotateOnly)
            {
                if (pathFinder.DefineAcceleration() == WayWardEnum.Gas)
                {
                    ApplyTorque(wheel);
                    // wheel.motorTorque = -speed;
                    wheel.brakeTorque = 0;
                }
                else
                {
                    wheel.motorTorque = 0;
                    wheel.brakeTorque = brakeTorque;
                }
            }
            foreach (var wheel in wheelsRotateAndSteer)
            {
                if (pathFinder.DefineAcceleration() == WayWardEnum.Gas)
                {
                    ApplyTorque(wheel);
                    // wheel.motorTorque = -speed;
                    wheel.brakeTorque = 0;
                }
                else
                {
                    wheel.motorTorque = 0;
                    wheel.brakeTorque = brakeTorque;
                }
            }
            foreach (var wheel in wheelsRotateAndSteer)
            {

                if (pathFinder.DefineRotation() == WayWardEnum.Left)
                {
                    if (wheel.steerAngle - steeringSpeed * Time.deltaTime > Mathf.Max(pathFinder.CalculateSignedAngle(), -steerAngle))
                    {
                        wheel.steerAngle -= steeringSpeed * Time.deltaTime;
                    }
                    else
                    {
                        wheel.steerAngle = Mathf.Max(pathFinder.CalculateSignedAngle(), -steerAngle);
                    }




                }



                if (pathFinder.DefineRotation() == WayWardEnum.Right)
                {
                    if (wheel.steerAngle + steeringSpeed * Time.deltaTime < Mathf.Min(pathFinder.CalculateSignedAngle(), steerAngle))
                    {
                        wheel.steerAngle += steeringSpeed * Time.deltaTime;
                    }
                    else
                    {
                        wheel.steerAngle = Mathf.Min(pathFinder.CalculateSignedAngle(), steerAngle);
                    }




                }



                if (pathFinder.DefineRotation() == WayWardEnum.Neutral)
                {
                    if (wheel.steerAngle <= -steeringSpeed * Time.deltaTime)
                        wheel.steerAngle += steeringSpeed * Time.deltaTime;
                    if (wheel.steerAngle >= steeringSpeed * Time.deltaTime)
                        wheel.steerAngle += -steeringSpeed * Time.deltaTime;

                }


            }
            {

            }


        }


       
       
    }



    public void ApplyTorque (WheelCollider wheel, bool forward = true)
    {


        Rigidbody rb = GetComponent<Rigidbody>();



        if (forward)
        {
            if (rb.linearVelocity.magnitude <= speed)
            {
                wheel.motorTorque = -accelerationRate * speed;
            }
            else
            {
                wheel.motorTorque = -speed;
            }
        }

        else
        {

            if (rb.linearVelocity.magnitude <= speed)
            {
                wheel.motorTorque = accelerationRate * speed;
            }
            else
            {
                wheel.motorTorque = speed;
            }

        }
       
    }
    
}
