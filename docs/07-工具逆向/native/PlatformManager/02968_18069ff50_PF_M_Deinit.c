
int PF_M_Deinit(void)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
                    /* 0x69ff50  1  PF_M_Deinit */
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807eaa90,&UNK_1807ea908,0x38);
  }
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  iVar2 = FUN_180616fa0(0x1808f6af0);
  if (iVar2 != 0) {
    cVar1 = FUN_18057a5b0(3);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,3,&UNK_1807eaa50,&UNK_1807ea908,0x3c,iVar2);
    }
  }
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  FUN_180616390(0x1808f6af0);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807eaad0,&UNK_1807ea908,0x40);
  }
  if ((uRam00000001809767c0 & 1) == 0) {
    uRam00000001809767c0 = uRam00000001809767c0 | 1;
    uRam00000001809767a8 = 7;
    uRam00000001809767a0 = 0;
    uRam0000000180976790 = 0;
    lRam00000001809767b0 = 0;
    lRam00000001809767b8 = 0;
    FUN_180745c88(&UNK_18075ee10);
  }
  if (lRam00000001809767b8 != 0) {
    SetEvent();
  }
  if (lRam00000001809767b0 != 0) {
    WaitForSingleObject(lRam00000001809767b0,0xffffffff);
    CloseHandle(lRam00000001809767b0);
    lRam00000001809767b0 = 0;
  }
  if (lRam00000001809767b8 != 0) {
    CloseHandle();
    lRam00000001809767b8 = 0;
  }
  uVar3 = FUN_18057a310();
  FUN_18057a380(uVar3);
  return iVar2;
}

