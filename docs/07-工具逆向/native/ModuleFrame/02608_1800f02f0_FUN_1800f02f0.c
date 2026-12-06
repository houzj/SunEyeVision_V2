
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

LPCSTR FUN_1800f02f0(LPCSTR param_1,LPCSTR param_2,longlong param_3)

{
  char cVar1;
  HANDLE pvVar2;
  undefined8 uVar3;
  LPVOID pvVar4;
  LPCSTR lpName;
  char *pcVar5;
  
  param_1[0x18] = '\x0f';
  param_1[0x19] = '\0';
  param_1[0x1a] = '\0';
  param_1[0x1b] = '\0';
  param_1[0x1c] = '\0';
  param_1[0x1d] = '\0';
  param_1[0x1e] = '\0';
  param_1[0x1f] = '\0';
  param_1[0x10] = '\0';
  param_1[0x11] = '\0';
  param_1[0x12] = '\0';
  param_1[0x13] = '\0';
  param_1[0x14] = '\0';
  param_1[0x15] = '\0';
  param_1[0x16] = '\0';
  param_1[0x17] = '\0';
  *param_1 = '\0';
  param_1[0x30] = '\0';
  param_1[0x31] = '\0';
  param_1[0x32] = '\0';
  param_1[0x33] = '\0';
  param_1[0x34] = '\0';
  param_1[0x35] = '\0';
  param_1[0x36] = '\0';
  param_1[0x37] = '\0';
  if (param_1 != param_2) {
    FUN_180006470(param_1,param_2,0,0xffffffffffffffff);
  }
  *(longlong *)(param_1 + 0x28) = param_3 + 0x80;
  lpName = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    lpName = *(LPCSTR *)param_2;
  }
  pvVar2 = OpenFileMappingA(0xf001f,0,lpName);
  GetLastError();
  *(HANDLE *)(param_1 + 0x20) = pvVar2;
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,0,"[%s@%d] Use shared memory %s, err = %d",
                  "CImageSharedMemInfo::CImageSharedMemInfo");
  }
  if (*(HANDLE *)(param_1 + 0x20) == (HANDLE)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      pcVar5 = "[%s@%d] SHM_OpenMapping fail";
LAB_1800f04a7:
      FUN_180015b40(uVar3,4,pcVar5,"CImageSharedMemInfo::CImageSharedMemInfo");
    }
  }
  else {
    pvVar4 = MapViewOfFile(*(HANDLE *)(param_1 + 0x20),0xf001f,0,0,*(SIZE_T *)(param_1 + 0x28));
    GetLastError();
    *(LPVOID *)(param_1 + 0x30) = pvVar4;
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,0,"[%s@%d] Open shared memory %s, size = %d, err = %d",
                    "CImageSharedMemInfo::CImageSharedMemInfo");
    }
    if (*(longlong *)(param_1 + 0x30) != 0) goto LAB_1800f04bf;
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      pcVar5 = "[%s@%d] MapViewOfFile fail";
      goto LAB_1800f04a7;
    }
  }
  param_1[0x28] = '\0';
  param_1[0x29] = '\0';
  param_1[0x2a] = '\0';
  param_1[0x2b] = '\0';
  param_1[0x2c] = '\0';
  param_1[0x2d] = '\0';
  param_1[0x2e] = '\0';
  param_1[0x2f] = '\0';
LAB_1800f04bf:
  *(longlong *)(param_1 + 0x38) = param_3;
  LOCK();
  DAT_1802b21f4 = DAT_1802b21f4 + 1;
  UNLOCK();
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,1,"[%s@%d] Create %s, remain %d","CImageSharedMemInfo::CImageSharedMemInfo")
    ;
  }
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    operator_delete(*(void **)param_2);
  }
  param_2[0x18] = '\x0f';
  param_2[0x19] = '\0';
  param_2[0x1a] = '\0';
  param_2[0x1b] = '\0';
  param_2[0x1c] = '\0';
  param_2[0x1d] = '\0';
  param_2[0x1e] = '\0';
  param_2[0x1f] = '\0';
  param_2[0x10] = '\0';
  param_2[0x11] = '\0';
  param_2[0x12] = '\0';
  param_2[0x13] = '\0';
  param_2[0x14] = '\0';
  param_2[0x15] = '\0';
  param_2[0x16] = '\0';
  param_2[0x17] = '\0';
  *param_2 = '\0';
  return param_1;
}

