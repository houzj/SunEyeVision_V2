
void FUN_1806e8f00(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = func_0x0001806e3890(param_3);
  if (cVar1 == '\0') {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180769078,&UNK_180769020);
  }
  plVar2 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x0001806e8f71. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar2 + 0x18))(plVar2,param_4);
  return;
}

