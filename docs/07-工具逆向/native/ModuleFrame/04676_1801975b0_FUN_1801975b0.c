
void FUN_1801975b0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"\"LookupMapValue\"",
                  "Field is not a map field.");
  }
  plVar2 = (longlong *)FUN_180194b60(param_1,param_2,param_3);
                    /* WARNING: Could not recover jumptable at 0x000180197621. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar2 + 8))(plVar2,param_4);
  return;
}

