
undefined8
FUN_1800c4ee0(longlong param_1,undefined8 param_2,longlong *param_3,undefined4 *param_4,
             longlong *param_5,undefined4 *param_6)

{
  int iVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong local_res8;
  
  iVar1 = _Mtx_lock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  local_res8 = FUN_1800ab0c0(param_1 + 0x70,param_2);
  if ((local_res8 == *(longlong *)(param_1 + 0x70)) ||
     (iVar1 = FUN_1800ab630(param_2,local_res8 + 0x20), iVar1 < 0)) {
    local_res8 = *(longlong *)(param_1 + 0x70);
  }
  if (local_res8 == *(longlong *)(param_1 + 0x70)) {
    uVar3 = 0xe0000008;
  }
  else {
    plVar2 = (longlong *)(local_res8 + 0x40);
    if (0xf < *(ulonglong *)(local_res8 + 0x58)) {
      plVar2 = (longlong *)*plVar2;
    }
    *param_3 = (longlong)plVar2;
    plVar2 = (longlong *)(local_res8 + 0x60);
    *param_4 = *(undefined4 *)(local_res8 + 0x50);
    if (0xf < *(ulonglong *)(local_res8 + 0x78)) {
      plVar2 = (longlong *)*plVar2;
    }
    uVar3 = 0;
    *param_5 = (longlong)plVar2;
    *param_6 = *(undefined4 *)(local_res8 + 0x70);
  }
  iVar1 = _Mtx_unlock(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return uVar3;
}

