
void FUN_180148d70(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  int iVar3;
  longlong local_res8;
  longlong *local_res10;
  longlong *local_res18;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  plVar1 = param_1 + 3;
  local_res10 = param_2;
  local_res18 = plVar1;
  iVar3 = _Mtx_lock(plVar1);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  local_res8 = *param_2;
  *param_2 = 0;
  (**(code **)(*param_1 + 0x40))(param_1,&local_res8,param_3,param_4,uVar4);
  iVar3 = _Mtx_unlock(plVar1);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  puVar2 = (undefined8 *)*param_2;
  if (puVar2 != (undefined8 *)0x0) {
    (**(code **)*puVar2)(puVar2,1);
  }
  return;
}

