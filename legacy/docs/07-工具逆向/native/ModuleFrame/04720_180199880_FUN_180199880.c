
undefined8 FUN_180199880(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong *plVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  cVar1 = FUN_180191e60(param_4);
  if (cVar1 == '\0') {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_4,"\"MapBegin\"","Field is not a map field.",
                  uVar3,uVar4);
  }
  FUN_180169290(param_2,param_3,param_4);
  plVar2 = (longlong *)FUN_180194b60(param_1,param_3,param_4);
  (**(code **)(*plVar2 + 0x28))(plVar2,param_2);
  return param_2;
}

