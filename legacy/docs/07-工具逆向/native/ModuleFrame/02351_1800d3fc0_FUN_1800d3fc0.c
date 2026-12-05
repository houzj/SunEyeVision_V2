
void FUN_1800d3fc0(longlong param_1)

{
  longlong *plVar1;
  longlong lVar2;
  char cVar3;
  BOOL BVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong local_28;
  undefined8 uStack_20;
  
  FUN_1801e5810();
  plVar1 = *(longlong **)(param_1 + 0x50);
  plVar7 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 8) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)(param_1 + 0x58) = 0;
  if (plVar7 != *(longlong **)(param_1 + 0x50)) {
    do {
      plVar1 = (longlong *)*plVar7;
      operator_delete(plVar7);
      plVar7 = plVar1;
    } while (plVar1 != (longlong *)*(longlong *)(param_1 + 0x50));
  }
  FUN_1800d6990(param_1 + 0x60,*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x60) + 8) = *(longlong *)(param_1 + 0x60);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x60) = *(undefined8 *)(param_1 + 0x60);
  *(longlong *)(*(longlong *)(param_1 + 0x60) + 0x10) = *(longlong *)(param_1 + 0x60);
  *(undefined8 *)(param_1 + 0x68) = 0;
  FUN_180070280(param_1 + 0x70);
  FUN_1801e5770(param_1);
  BVar4 = SetEvent(*(HANDLE *)(param_1 + 8));
  if (BVar4 == 0) {
    GetLastError();
  }
  BVar4 = SetEvent(*(HANDLE *)(param_1 + 0x10));
  if (BVar4 == 0) {
    GetLastError();
  }
  if (*(longlong *)(param_1 + 0x40) != 0) {
    lVar2 = *(longlong *)(param_1 + 0x40);
    uVar6 = *(undefined8 *)(param_1 + 0x48);
    if ((((lVar2 != 0) &&
         (local_28 = lVar2, uStack_20 = uVar6, iVar5 = FUN_1801e47a0(&local_28,0), iVar5 != 3)) &&
        (local_28 = lVar2, uStack_20 = uVar6, iVar5 = FUN_1801e4350(&local_28,0), iVar5 != 0)) &&
       (cVar3 = FUN_18001dbc0(4), cVar3 != '\0')) {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,4,"[%s@%d] Wait for thread to exit failed, return code: %d",
                    "CModuleRstDispatcher::Stop",0xe8,iVar5);
    }
  }
  if (*(HANDLE *)(param_1 + 0x10) != (HANDLE)0x0) {
    BVar4 = CloseHandle(*(HANDLE *)(param_1 + 0x10));
    if (BVar4 == 0) {
      GetLastError();
    }
    *(undefined8 *)(param_1 + 0x10) = 0;
  }
  if (*(HANDLE *)(param_1 + 8) != (HANDLE)0x0) {
    BVar4 = CloseHandle(*(HANDLE *)(param_1 + 8));
    if (BVar4 == 0) {
      GetLastError();
    }
    *(undefined8 *)(param_1 + 8) = 0;
  }
  if (*(HANDLE *)(param_1 + 0x18) != (HANDLE)0x0) {
    BVar4 = CloseHandle(*(HANDLE *)(param_1 + 0x18));
    if (BVar4 == 0) {
      GetLastError();
    }
    *(undefined8 *)(param_1 + 0x18) = 0;
  }
  return;
}

