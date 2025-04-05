using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class Character_SC : Identity_SC
{
    public Identity_SC characterIdentity;
    public List<Dice_SC> dices = new List<Dice_SC>();
    public Job_SC job;
    [SerializeField] private int endurance;
    [SerializeField] private int strength;
    [SerializeField] private int agility;
    [SerializeField] private int constitution;
    [SerializeField] private int perception;
    [SerializeField] private int knowledge;
    [SerializeField] private int willpower;
    [SerializeField] private int luck;
    [SerializeField] private int initiative;
    [SerializeField] private int hunger;
    [SerializeField] private int carryCapacity;
    [SerializeField] private int money;
}