
HANDLE FUN_1800811f0(longlong param_1)

{
  char cVar1;
  int iVar2;
  BOOL BVar3;
  HANDLE hEvent;
  undefined8 uVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined1 local_40 [24];
  undefined1 local_28 [32];
  
  iVar2 = _Mtx_lock(param_1 + 8);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  if (*(longlong *)(param_1 + 0x68) == 0) {
    hEvent = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
    if (hEvent == (HANDLE)0x0) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Create event fail","CDelayQueue::GetDelayEvent",0x159);
      }
    }
  }
  else {
    uVar4 = FUN_180081e10(param_1 + 0x48,local_40);
    plVar5 = (longlong *)FUN_180081ff0(uVar4,local_28);
    lVar6 = 0;
    if ((longlong *)*plVar5 != (longlong *)0x0) {
      lVar6 = *(longlong *)*plVar5;
    }
    hEvent = *(HANDLE *)
              (*(longlong *)
                (*(longlong *)(lVar6 + 8) +
                (*(longlong *)(lVar6 + 0x10) - 1U & (ulonglong)plVar5[2] >> 1) * 8) +
              (ulonglong)((uint)plVar5[2] & 1) * 8);
    plVar5 = (longlong *)(param_1 + 0x68);
    *plVar5 = *plVar5 + -1;
    if (*plVar5 == 0) {
      *(undefined8 *)(param_1 + 0x60) = 0;
    }
    BVar3 = ResetEvent(hEvent);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  iVar2 = _Mtx_unlock(param_1 + 8);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  return hEvent;
}

