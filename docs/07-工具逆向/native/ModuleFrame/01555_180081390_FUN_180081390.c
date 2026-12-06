
void FUN_180081390(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  int iVar3;
  BOOL BVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined8 local_res8;
  undefined1 local_res10 [8];
  undefined1 local_58 [24];
  undefined1 local_40 [24];
  
  iVar3 = _Mtx_lock(param_1 + 8);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  lVar8 = *(longlong *)(param_1 + 0x68);
  while (lVar8 != 0) {
    uVar5 = FUN_180081e10(param_1 + 0x48,local_58);
    plVar6 = (longlong *)FUN_180081ff0(uVar5,local_40);
    lVar8 = 0;
    if ((longlong *)*plVar6 != (longlong *)0x0) {
      lVar8 = *(longlong *)*plVar6;
    }
    BVar4 = CloseHandle(*(HANDLE *)
                         (*(longlong *)
                           (*(longlong *)(lVar8 + 8) +
                           ((ulonglong)plVar6[2] >> 1 & *(longlong *)(lVar8 + 0x10) - 1U) * 8) +
                         (ulonglong)((uint)plVar6[2] & 1) * 8));
    if (BVar4 == 0) {
      GetLastError();
    }
    plVar6 = (longlong *)(param_1 + 0x68);
    *plVar6 = *plVar6 + -1;
    if (*plVar6 == 0) {
      *(undefined8 *)(param_1 + 0x60) = 0;
    }
    lVar8 = *(longlong *)(param_1 + 0x68);
  }
  iVar3 = _Mtx_unlock(param_1 + 8);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  iVar3 = _Mtx_lock(param_1 + 0x18);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  puVar1 = *(undefined8 **)(param_1 + 0xb0);
  for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
    BVar4 = CloseHandle((HANDLE)puVar2[2]);
    if (BVar4 == 0) {
      GetLastError();
    }
  }
  FUN_180081800(param_1 + 0xb0);
  iVar3 = _Mtx_unlock(param_1 + 0x18);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  iVar3 = _Mtx_lock(param_1 + 0x10);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x70);
  for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
    BVar4 = CloseHandle((HANDLE)puVar2[2]);
    if (BVar4 == 0) {
      GetLastError();
    }
  }
  plVar6 = *(longlong **)(param_1 + 0x70);
  plVar7 = (longlong *)*plVar6;
  *plVar6 = (longlong)plVar6;
  *(longlong *)(*(longlong *)(param_1 + 0x70) + 8) = *(longlong *)(param_1 + 0x70);
  *(undefined8 *)(param_1 + 0x78) = 0;
  if (plVar7 != *(longlong **)(param_1 + 0x70)) {
    do {
      plVar6 = (longlong *)*plVar7;
      operator_delete(plVar7);
      plVar7 = plVar6;
    } while (plVar6 != (longlong *)*(longlong *)(param_1 + 0x70));
  }
  local_res8 = *(undefined8 *)(param_1 + 0x70);
  uVar5 = *(undefined8 *)(param_1 + 0x80);
  *(undefined8 *)(param_1 + 0x88) = uVar5;
  FUN_1800705b0((undefined8 *)(param_1 + 0x80),local_res10,uVar5,0x10,&local_res8);
  *(undefined8 *)(param_1 + 0x98) = 7;
  *(undefined8 *)(param_1 + 0xa0) = 8;
  iVar3 = _Mtx_unlock(param_1 + 0x10);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  return;
}

