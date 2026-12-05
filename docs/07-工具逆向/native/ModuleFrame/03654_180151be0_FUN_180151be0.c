
void FUN_180151be0(undefined4 *param_1)

{
  undefined8 *puVar1;
  int iVar2;
  undefined8 local_28;
  undefined8 uStack_20;
  undefined4 local_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  if (param_1[2] == 0) {
    std::_Throw_Cpp_error(1);
  }
  if (param_1[2] == 0) {
    std::_Throw_Cpp_error(1);
  }
  puVar1 = (undefined8 *)_Thrd_current(&local_18);
  local_28 = *puVar1;
  uStack_20 = puVar1[1];
  local_18 = *param_1;
  uStack_14 = param_1[1];
  uStack_10 = param_1[2];
  uStack_c = param_1[3];
  iVar2 = _Thrd_equal(&local_18,&local_28);
  if (iVar2 != 0) {
    std::_Throw_Cpp_error(5);
  }
  local_18 = *param_1;
  uStack_14 = param_1[1];
  uStack_10 = param_1[2];
  uStack_c = param_1[3];
  iVar2 = _Thrd_join(&local_18,0);
  if (iVar2 != 0) {
    std::_Throw_Cpp_error(2);
  }
  param_1[2] = 0;
  return;
}

