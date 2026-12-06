
void FUN_180199a40(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"\"MapSize\"","Field is not a map field.");
  }
  plVar2 = (longlong *)FUN_180194b60(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x000180199aa1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar2 + 0x38))(plVar2);
  return;
}

