
void FUN_18001e400(longlong param_1,uint param_2,undefined8 param_3,undefined8 param_4)

{
  uint *puVar1;
  uint *puVar2;
  int iVar3;
  uint local_res10 [2];
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  iVar3 = _Mtx_lock(param_1 + 0x40);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  *(uint *)(param_1 + 0x58) = *(uint *)(param_1 + 0x58) | param_2;
  puVar1 = *(uint **)(param_1 + 0x68);
  local_res10[0] = param_2;
  if ((local_res10 < puVar1) && (puVar2 = *(uint **)(param_1 + 0x60), puVar2 <= local_res10)) {
    if (puVar1 == *(uint **)(param_1 + 0x70)) {
      FUN_18001f010(param_1 + 0x60,1,param_3,param_4,uVar4);
    }
    if (*(undefined4 **)(param_1 + 0x68) != (undefined4 *)0x0) {
      **(undefined4 **)(param_1 + 0x68) =
           *(undefined4 *)
            (*(longlong *)(param_1 + 0x60) + ((longlong)local_res10 - (longlong)puVar2 >> 2) * 4);
    }
  }
  else {
    if (puVar1 == *(uint **)(param_1 + 0x70)) {
      FUN_18001f010(param_1 + 0x60,1,param_3,param_4,uVar4);
    }
    if (*(uint **)(param_1 + 0x68) != (uint *)0x0) {
      **(uint **)(param_1 + 0x68) = param_2;
    }
  }
  *(longlong *)(param_1 + 0x68) = *(longlong *)(param_1 + 0x68) + 4;
  iVar3 = _Mtx_unlock(param_1 + 0x40);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  return;
}

