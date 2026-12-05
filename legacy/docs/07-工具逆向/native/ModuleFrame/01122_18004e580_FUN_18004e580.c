
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 *
FUN_18004e580(undefined8 param_1,undefined1 *param_2,undefined8 param_3,undefined4 param_4,
             undefined8 param_5,int param_6,int param_7)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_178 [32];
  undefined4 local_158;
  undefined4 local_148;
  char local_138 [256];
  ulonglong local_38;
  longlong lVar3;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  lVar2 = 0;
  local_148 = 0;
  local_138[0] = '\0';
  memset(local_138 + 1,0,0xff);
  if (param_7 < 5) {
    if (param_6 == 6) {
      sprintf_s(local_138,0x100,"%s");
    }
    else {
      local_158 = param_4;
      sprintf_s(local_138,0x100,"%d-Group-%d.mdata");
    }
  }
  else {
    sprintf_s(local_138,0x100,"Group-%d.mdata");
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

