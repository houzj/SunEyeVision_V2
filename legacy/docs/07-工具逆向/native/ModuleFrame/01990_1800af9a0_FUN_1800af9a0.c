
void FUN_1800af9a0(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  BOOL BVar3;
  int iVar4;
  undefined8 uVar5;
  longlong local_28;
  undefined8 uStack_20;
  
  FUN_1800b03d0();
  BVar3 = SetEvent(*(HANDLE *)(param_1 + 0x28));
  if (BVar3 == 0) {
    GetLastError();
  }
  lVar1 = *(longlong *)(param_1 + 0x30);
  uVar5 = *(undefined8 *)(param_1 + 0x38);
  if ((((lVar1 != 0) &&
       (local_28 = lVar1, uStack_20 = uVar5, iVar4 = FUN_1801e47a0(&local_28,0), iVar4 != 3)) &&
      (local_28 = lVar1, uStack_20 = uVar5, iVar4 = FUN_1801e4350(&local_28,0), iVar4 != 0)) &&
     (cVar2 = FUN_18001dbc0(4), cVar2 != '\0')) {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,4,"[%s@%d] Wait for thread to exit failed, return code: %d",
                  "CMemoryPoolForProcess::UnInit",0x3b,iVar4);
  }
  if (*(HANDLE *)(param_1 + 0x28) != (HANDLE)0x0) {
    BVar3 = CloseHandle(*(HANDLE *)(param_1 + 0x28));
    if (BVar3 == 0) {
      GetLastError();
    }
    *(undefined8 *)(param_1 + 0x28) = 0;
  }
  return;
}

