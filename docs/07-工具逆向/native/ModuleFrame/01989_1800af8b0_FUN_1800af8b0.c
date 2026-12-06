
undefined4 FUN_1800af8b0(longlong param_1)

{
  undefined8 uVar1;
  char cVar2;
  int iVar3;
  HANDLE pvVar4;
  undefined1 local_res8 [32];
  
  pvVar4 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  *(HANDLE *)(param_1 + 0x28) = pvVar4;
  if (pvVar4 == (HANDLE)0x0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,4,"[%s@%d] Create exit event failed","CMemoryPoolForProcess::Init",0x23);
    }
  }
  else {
    FUN_1801e3930(local_res8);
    FUN_1801e3990(local_res8,0);
    iVar3 = FUN_1801e3f50(param_1 + 0x30,local_res8,FUN_1800af750,param_1);
    FUN_1801e38e0(local_res8);
    if (iVar3 == 0) {
      return 1;
    }
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,4,"[%s@%d] Create free memory thread failed","CMemoryPoolForProcess::Init"
                    ,0x2a);
      return 0;
    }
  }
  return 0;
}

