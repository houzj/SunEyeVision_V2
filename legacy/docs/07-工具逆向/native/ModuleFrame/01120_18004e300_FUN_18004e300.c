
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 *
FUN_18004e300(undefined8 param_1,undefined1 *param_2,undefined8 param_3,undefined4 param_4,
             undefined8 *param_5,undefined8 param_6,int param_7,int param_8)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_178 [32];
  undefined8 *local_158;
  undefined8 *local_150;
  undefined4 local_148;
  char local_138 [256];
  ulonglong local_38;
  longlong lVar3;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  lVar2 = 0;
  local_148 = 0;
  local_138[0] = '\0';
  memset(local_138 + 1,0,0xff);
  if (param_8 < 5) {
    if (param_7 == 6) {
      sprintf_s(local_138,0x100,"%s");
    }
    else {
      if (0xf < (ulonglong)param_5[3]) {
        param_5 = (undefined8 *)*param_5;
      }
      local_158 = (undefined8 *)CONCAT44(local_158._4_4_,param_4);
      local_150 = param_5;
      sprintf_s(local_138,0x100,"%d-%d-%s.mdata");
    }
  }
  else {
    if (0xf < (ulonglong)param_5[3]) {
      param_5 = (undefined8 *)*param_5;
    }
    local_158 = param_5;
    sprintf_s(local_138,0x100,"%d-%s.mdata");
  }
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  if (local_138[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_138[lVar1] != '\0');
  }
  FUN_180006300(param_2,local_138,lVar2);
  return param_2;
}

