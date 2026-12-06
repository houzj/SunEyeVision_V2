
undefined8 *
FUN_1800d9910(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x38);
  if (puVar1 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::_Ref_count_obj<MODULE_STATE_INFO>::vftable;
    if (puVar1 + 2 != (undefined8 *)0x0) {
      puVar1[2] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[6] = 0;
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar1 + 2,puVar1,param_4,1,uVar2);
  return param_1;
}

