
undefined8 FUN_1806eb160(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong *plVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  cVar1 = func_0x0001806e3890(param_4);
  if (cVar1 == '\0') {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_4,&UNK_1807690a0,&UNK_180769020,uVar3,uVar4);
  }
  FUN_1806babb0(param_2,param_3,param_4);
  plVar2 = (longlong *)FUN_1806e6490(param_1,param_3,param_4);
  (**(code **)(*plVar2 + 0x30))(plVar2,param_2);
  return param_2;
}

