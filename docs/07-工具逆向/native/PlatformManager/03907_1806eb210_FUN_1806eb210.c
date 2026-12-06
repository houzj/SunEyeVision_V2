
void FUN_1806eb210(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = func_0x0001806e3890(param_3);
  if (cVar1 == '\0') {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_1807690b0,&UNK_180769020);
  }
  plVar2 = (longlong *)FUN_1806e6490(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x0001806eb271. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar2 + 0x38))(plVar2);
  return;
}

