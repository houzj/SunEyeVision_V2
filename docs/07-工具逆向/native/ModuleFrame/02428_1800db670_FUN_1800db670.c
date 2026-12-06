
void FUN_1800db670(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  BOOL BVar4;
  int iVar5;
  undefined8 uVar6;
  longlong local_28;
  longlong lStack_20;
  
  if (((HANDLE)param_1[2] != (HANDLE)0x0) && (BVar4 = SetEvent((HANDLE)param_1[2]), BVar4 == 0)) {
    GetLastError();
  }
  if (*param_1 != 0) {
    lVar1 = *param_1;
    lVar2 = param_1[1];
    if ((((lVar1 != 0) &&
         (local_28 = lVar1, lStack_20 = lVar2, iVar5 = FUN_1801e47a0(&local_28,0), iVar5 != 3)) &&
        (local_28 = lVar1, lStack_20 = lVar2, iVar5 = FUN_1801e4350(&local_28,0), iVar5 != 0)) &&
       (cVar3 = FUN_18001dbc0(4), cVar3 != '\0')) {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,4,"[%s@%d] Wait for thread to exit failed, return code: %d",
                    "CPreLoadResource::Release",100,iVar5);
    }
  }
  return;
}

