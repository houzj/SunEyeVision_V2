
void FUN_18063cbf0(undefined4 *param_1)

{
  undefined8 *puVar1;
  int iVar2;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  if (param_1[2] == 0) {
    __Throw_Cpp_error_std__YAXH_Z(1);
  }
  if (param_1[2] == 0) {
    __Throw_Cpp_error_std__YAXH_Z(1);
  }
  puVar1 = (undefined8 *)_Thrd_current(&uStack_18);
  uStack_28 = *puVar1;
  uStack_20 = puVar1[1];
  uStack_18 = *param_1;
  uStack_14 = param_1[1];
  uStack_10 = param_1[2];
  uStack_c = param_1[3];
  iVar2 = _Thrd_equal(&uStack_18,&uStack_28);
  if (iVar2 != 0) {
    __Throw_Cpp_error_std__YAXH_Z(5);
  }
  uStack_18 = *param_1;
  uStack_14 = param_1[1];
  uStack_10 = param_1[2];
  uStack_c = param_1[3];
  iVar2 = _Thrd_join(&uStack_18,0);
  if (iVar2 != 0) {
    __Throw_Cpp_error_std__YAXH_Z(2);
  }
  param_1[2] = 0;
  return;
}

