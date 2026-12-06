
undefined8 *
FUN_18009b050(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x70);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::_Ref_count_obj<vm::ModuleResult>::vftable;
    if (puVar1 + 2 != (undefined8 *)0x0) {
      puVar1[2] = vm::ModuleResult::vftable;
      puVar1[3] = 0;
      puVar1[9] = 0;
      puVar1[10] = 0;
      puVar1[0xb] = 0;
      *(undefined4 *)((longlong)puVar1 + 0x24) = 0;
      *(undefined4 *)(puVar1 + 5) = 1;
      *(undefined4 *)((longlong)puVar1 + 0x2c) = 1;
      puVar1[6] = 0;
      puVar1[7] = 0;
      puVar1[8] = 0;
      puVar1[0xc] = 0;
      *(undefined4 *)(puVar1 + 0xd) = 0;
      *(undefined4 *)(puVar1 + 4) = 0;
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar1 + 2,puVar1,param_4,1,uVar2);
  return param_1;
}

