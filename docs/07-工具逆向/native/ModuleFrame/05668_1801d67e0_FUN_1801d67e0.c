
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d67e0(char *param_1,longlong *param_2)

{
  longlong lVar1;
  char ****_Str;
  undefined4 uVar2;
  double dVar3;
  undefined4 extraout_XMM0_Db;
  undefined4 uVar4;
  undefined1 auStack_78 [32];
  char *local_58;
  char *local_50;
  char ***local_48 [2];
  int local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  dVar3 = strtod(param_1,&local_58);
  if (param_2 != (longlong *)0x0) {
    *param_2 = (longlong)local_58;
  }
  uVar2 = SUB84(dVar3,0);
  uVar4 = (int)((ulonglong)dVar3 >> 0x20);
  if (*local_58 == '.') {
    FUN_1801d6570(local_48,param_1);
    _Str = local_48;
    if (0xf < local_30) {
      _Str = (char ****)local_48[0];
    }
    dVar3 = strtod((char *)_Str,&local_50);
    extraout_XMM0_Db = (undefined4)((ulonglong)dVar3 >> 0x20);
    if (((longlong)local_58 - (longlong)param_1 < (longlong)local_50 - (longlong)_Str) &&
       (param_2 != (longlong *)0x0)) {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (param_1[lVar1] != '\0');
      *param_2 = (longlong)
                 (local_50 +
                 (longlong)(param_1 + (-(longlong)_Str - (longlong)(local_38 - (int)lVar1))));
    }
    uVar2 = SUB84(dVar3,0);
    uVar4 = extraout_XMM0_Db;
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  return CONCAT44(uVar4,uVar2);
}

