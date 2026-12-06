
undefined8 *
FUN_18009afa0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  puVar2 = operator_new(0x18);
  if (puVar2 == (undefined8 *)0x0) {
    puVar2 = (undefined8 *)0x0;
  }
  else {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = std::_Ref_count_obj<std::mutex>::vftable;
    if (puVar2 + 2 != (undefined8 *)0x0) {
      iVar1 = _Mtx_init(puVar2 + 2,2);
      if (iVar1 != 0) {
        std::_Throw_C_error(iVar1);
      }
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar2 + 2,puVar2,param_4,1,uVar3);
  return param_1;
}

