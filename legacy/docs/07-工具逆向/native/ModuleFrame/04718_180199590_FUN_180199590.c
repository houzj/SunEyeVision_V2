
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180199590(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4,
                  longlong param_5)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"\"InsertOrLookupMapValue\"",
                  "Field is not a map field.");
  }
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  FUN_180006300(&local_50,"value",5);
  lVar2 = FUN_1801837b0(*(undefined8 *)(param_3 + 0x68),&local_50);
  *(undefined4 *)(param_5 + 8) =
       *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar2 + 0x3c) * 4);
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  plVar3 = (longlong *)FUN_180194e30(param_1,param_2,param_3);
  (**(code **)(*plVar3 + 0x10))(plVar3,param_4,param_5);
  return;
}

