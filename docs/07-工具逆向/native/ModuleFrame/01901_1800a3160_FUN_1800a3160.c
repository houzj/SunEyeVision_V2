
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800a3160(longlong param_1,char *param_2,char *param_3,int param_4,int *param_5)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_a8 [32];
  char local_88 [64];
  ulonglong local_48;
  longlong lVar4;
  
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((param_3 == (char *)0x0) || (param_5 == (int *)0x0)) {
    return 0xe0000001;
  }
  local_88[0] = '\0';
  local_88[1] = '\0';
  local_88[2] = '\0';
  local_88[3] = '\0';
  local_88[4] = '\0';
  local_88[5] = '\0';
  local_88[6] = '\0';
  local_88[7] = '\0';
  local_88[8] = '\0';
  local_88[9] = '\0';
  local_88[10] = '\0';
  local_88[0xb] = '\0';
  local_88[0xc] = '\0';
  local_88[0xd] = '\0';
  local_88[0xe] = '\0';
  local_88[0xf] = '\0';
  local_88[0x10] = '\0';
  local_88[0x11] = '\0';
  local_88[0x12] = '\0';
  local_88[0x13] = '\0';
  local_88[0x14] = '\0';
  local_88[0x15] = '\0';
  local_88[0x16] = '\0';
  local_88[0x17] = '\0';
  local_88[0x18] = '\0';
  local_88[0x19] = '\0';
  local_88[0x1a] = '\0';
  local_88[0x1b] = '\0';
  local_88[0x1c] = '\0';
  local_88[0x1d] = '\0';
  local_88[0x1e] = '\0';
  local_88[0x1f] = '\0';
  local_88[0x20] = '\0';
  local_88[0x21] = '\0';
  local_88[0x22] = '\0';
  local_88[0x23] = '\0';
  local_88[0x24] = '\0';
  local_88[0x25] = '\0';
  local_88[0x26] = '\0';
  local_88[0x27] = '\0';
  local_88[0x28] = '\0';
  local_88[0x29] = '\0';
  local_88[0x2a] = '\0';
  local_88[0x2b] = '\0';
  local_88[0x2c] = '\0';
  local_88[0x2d] = '\0';
  local_88[0x2e] = '\0';
  local_88[0x2f] = '\0';
  local_88[0x30] = '\0';
  local_88[0x31] = '\0';
  local_88[0x32] = '\0';
  local_88[0x33] = '\0';
  local_88[0x34] = '\0';
  local_88[0x35] = '\0';
  local_88[0x36] = '\0';
  local_88[0x37] = '\0';
  local_88[0x38] = '\0';
  local_88[0x39] = '\0';
  local_88[0x3a] = '\0';
  local_88[0x3b] = '\0';
  local_88[0x3c] = '\0';
  local_88[0x3d] = '\0';
  local_88[0x3e] = '\0';
  local_88[0x3f] = 0;
  iVar2 = _stricmp(param_2,"LoopTimeGap");
  if (((iVar2 != 0) && (iVar2 = _stricmp(param_2,"DataType"), iVar2 != 0)) &&
     (iVar2 = _stricmp(param_2,"CmpType"), iVar2 != 0)) {
    iVar2 = _stricmp(param_2,"EnableBreak");
    if ((iVar2 == 0) || (iVar2 = _stricmp(param_2,"EnableLoop"), iVar2 == 0)) {
      sprintf_s(local_88,0x40,"%s");
      goto LAB_1800a32cc;
    }
    iVar2 = _stricmp(param_2,"LoopStep");
    if (iVar2 != 0) {
      iVar2 = _stricmp(param_2,"DynamicInData");
      if (iVar2 == 0) {
        *param_5 = *(int *)(param_1 + 0x1d0);
        if (param_4 < *(int *)(param_1 + 0x1d0)) {
          return 0xe0000012;
        }
        memcpy(param_3,*(void **)(param_1 + 0x1c0),(longlong)*(int *)(param_1 + 0x1d0));
        return 0;
      }
      iVar2 = _stricmp(param_2,"DynamicOutData");
      if (iVar2 != 0) {
        return 0xe000030d;
      }
      *param_5 = *(int *)(param_1 + 0x1e8);
      if (param_4 < *(int *)(param_1 + 0x1e8)) {
        return 0xe0000012;
      }
      memcpy(param_3,*(void **)(param_1 + 0x1d8),(longlong)*(int *)(param_1 + 0x1e8));
      return 0;
    }
  }
  sprintf_s(local_88,0x40,"%d");
LAB_1800a32cc:
  lVar4 = -1;
  do {
    lVar3 = lVar4 + 1;
    lVar1 = lVar4 + 1;
    lVar4 = lVar3;
  } while (local_88[lVar1] != '\0');
  iVar2 = (int)lVar3 + 1;
  *param_5 = iVar2;
  if (param_4 < iVar2) {
    return 0xe0000012;
  }
  sprintf_s(param_3,(longlong)param_4,"%s");
  return 0;
}

