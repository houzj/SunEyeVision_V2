
ulonglong FUN_1801e5810(longlong *param_1)

{
  longlong lVar1;
  DWORD *pDVar2;
  uint uVar3;
  DWORD dwErrCode;
  ulonglong uVar4;
  LPVOID pvVar5;
  code *local_28;
  longlong local_20;
  LPVOID local_18;
  
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if ((*param_1 != -1) || (uVar4 = FUN_1801e7960(), (uVar4 & 0xffffffef) == 0)) {
    lVar1 = *param_1;
    if (*(int *)(lVar1 + 0x24) != 0xfacade2) {
      return 0x16;
    }
    uVar4 = FUN_1801e4bd0(lVar1);
    if ((int)uVar4 == 0) {
      uVar3 = FUN_1801e4bd0(lVar1 + 8);
      if (uVar3 != 0) {
        FUN_1801e51b0(lVar1);
        return (ulonglong)uVar3;
      }
      if (*(int *)(lVar1 + 0x1c) == 0) {
        if (0 < *(int *)(lVar1 + 0x20)) {
          *(int *)(lVar1 + 0x18) = *(int *)(lVar1 + 0x18) - *(int *)(lVar1 + 0x20);
          *(undefined4 *)(lVar1 + 0x20) = 0;
        }
        if (0 < *(int *)(lVar1 + 0x18)) {
          *(int *)(lVar1 + 0x20) = -*(int *)(lVar1 + 0x18);
          pDVar2 = DAT_1802b19a8;
          local_28 = FUN_1801e7930;
          local_20 = lVar1;
          if (DAT_1802b19a8 == (DWORD *)0x0) {
            pvVar5 = (LPVOID)0x0;
          }
          else {
            dwErrCode = GetLastError();
            pvVar5 = TlsGetValue(*pDVar2);
            SetLastError(dwErrCode);
          }
          local_18 = pvVar5;
          FUN_1801e5ce0(DAT_1802b19a8,&local_28);
          do {
            uVar3 = FUN_1801e6e40(lVar1 + 0x10,lVar1 + 8,0);
            if (uVar3 != 0) break;
          } while (*(int *)(lVar1 + 0x20) < 0);
          FUN_1801e7550(uVar3 != 0);
          if (uVar3 != 0) {
            return (ulonglong)uVar3;
          }
          *(undefined4 *)(lVar1 + 0x18) = 0;
        }
      }
      uVar4 = 0;
      *(int *)(lVar1 + 0x1c) = *(int *)(lVar1 + 0x1c) + 1;
    }
  }
  return uVar4;
}

