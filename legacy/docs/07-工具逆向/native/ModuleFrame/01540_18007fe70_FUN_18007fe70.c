
void FUN_18007fe70(longlong param_1)

{
  int iVar1;
  BOOL BVar2;
  DWORD DVar3;
  
  if (*(char *)(param_1 + 0x110) != '\0') {
    *(undefined1 *)(param_1 + 0x110) = 0;
    iVar1 = _Mtx_lock();
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    if (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30)) {
      do {
        FUN_1800815a0(param_1 + 0x28);
      } while (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30));
    }
    iVar1 = _Mtx_unlock(param_1);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x100));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x108),0xffffffff);
    if (((DVar3 != 0) && (DVar3 != 0x80)) && (DVar3 != 0x102)) {
      GetLastError();
    }
  }
  if (*(longlong *)(param_1 + 0x100) != 0) {
    FUN_180081320(param_1);
    *(undefined8 *)(param_1 + 0x100) = 0;
  }
  if (*(longlong *)(param_1 + 0x108) != 0) {
    FUN_180081320(param_1);
    *(undefined8 *)(param_1 + 0x108) = 0;
  }
  FUN_180081390(param_1);
  return;
}

