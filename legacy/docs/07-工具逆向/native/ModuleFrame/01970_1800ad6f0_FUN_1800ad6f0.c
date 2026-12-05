
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800ad6f0(undefined8 param_1,char *param_2,char *param_3,int *param_4)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  char local_78 [64];
  ulonglong local_38;
  longlong lVar4;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((param_3 == (char *)0x0) || (param_4 == (int *)0x0)) {
    uVar5 = 0xe0000001;
  }
  else {
    uVar5 = 0;
    local_78[0] = '\0';
    local_78[1] = '\0';
    local_78[2] = '\0';
    local_78[3] = '\0';
    local_78[4] = '\0';
    local_78[5] = '\0';
    local_78[6] = '\0';
    local_78[7] = '\0';
    local_78[8] = '\0';
    local_78[9] = '\0';
    local_78[10] = '\0';
    local_78[0xb] = '\0';
    local_78[0xc] = '\0';
    local_78[0xd] = '\0';
    local_78[0xe] = '\0';
    local_78[0xf] = '\0';
    local_78[0x10] = '\0';
    local_78[0x11] = '\0';
    local_78[0x12] = '\0';
    local_78[0x13] = '\0';
    local_78[0x14] = '\0';
    local_78[0x15] = '\0';
    local_78[0x16] = '\0';
    local_78[0x17] = '\0';
    local_78[0x18] = '\0';
    local_78[0x19] = '\0';
    local_78[0x1a] = '\0';
    local_78[0x1b] = '\0';
    local_78[0x1c] = '\0';
    local_78[0x1d] = '\0';
    local_78[0x1e] = '\0';
    local_78[0x1f] = '\0';
    local_78[0x20] = '\0';
    local_78[0x21] = '\0';
    local_78[0x22] = '\0';
    local_78[0x23] = '\0';
    local_78[0x24] = '\0';
    local_78[0x25] = '\0';
    local_78[0x26] = '\0';
    local_78[0x27] = '\0';
    local_78[0x28] = '\0';
    local_78[0x29] = '\0';
    local_78[0x2a] = '\0';
    local_78[0x2b] = '\0';
    local_78[0x2c] = '\0';
    local_78[0x2d] = '\0';
    local_78[0x2e] = '\0';
    local_78[0x2f] = '\0';
    local_78[0x30] = '\0';
    local_78[0x31] = '\0';
    local_78[0x32] = '\0';
    local_78[0x33] = '\0';
    local_78[0x34] = '\0';
    local_78[0x35] = '\0';
    local_78[0x36] = '\0';
    local_78[0x37] = '\0';
    local_78[0x38] = '\0';
    local_78[0x39] = '\0';
    local_78[0x3a] = '\0';
    local_78[0x3b] = '\0';
    local_78[0x3c] = '\0';
    local_78[0x3d] = '\0';
    local_78[0x3e] = '\0';
    local_78[0x3f] = 0;
    iVar2 = _stricmp(param_2,"LoopTimeGap");
    if (((iVar2 == 0) || (iVar2 = _stricmp(param_2,"DataType"), iVar2 == 0)) ||
       (iVar2 = _stricmp(param_2,"CmpType"), iVar2 == 0)) {
      sprintf_s(local_78,0x40,"%d");
    }
    else {
      iVar2 = _stricmp(param_2,"EnableBreak");
      if (iVar2 != 0) {
        return 0xe000030d;
      }
      sprintf_s(local_78,0x40,"%s");
    }
    lVar4 = -1;
    do {
      lVar3 = lVar4 + 1;
      lVar1 = lVar4 + 1;
      lVar4 = lVar3;
    } while (local_78[lVar1] != '\0');
    iVar2 = (int)lVar3 + 1;
    *param_4 = iVar2;
    if (iVar2 < 0x401) {
      sprintf_s(param_3,0x400,"%s");
    }
    else {
      uVar5 = 0xe0000012;
    }
  }
  return uVar5;
}

