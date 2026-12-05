
void FUN_1806490a0(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  int iVar3;
  longlong lStackX_8;
  longlong *plStackX_10;
  longlong *plStackX_18;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  plVar1 = param_1 + 3;
  plStackX_10 = param_2;
  plStackX_18 = plVar1;
  iVar3 = _Mtx_lock(plVar1);
  if (iVar3 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar3);
  }
  lStackX_8 = *param_2;
  *param_2 = 0;
  (**(code **)(*param_1 + 0x40))(param_1,&lStackX_8,param_3,param_4,uVar4);
  iVar3 = _Mtx_unlock(plVar1);
  if (iVar3 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar3);
  }
  puVar2 = (undefined8 *)*param_2;
  if (puVar2 != (undefined8 *)0x0) {
    (**(code **)*puVar2)(puVar2,1);
  }
  return;
}

