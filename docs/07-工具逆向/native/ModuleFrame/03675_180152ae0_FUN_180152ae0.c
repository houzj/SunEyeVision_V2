
undefined8 *
FUN_180152ae0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  puVar2 = operator_new(0x98);
  if (puVar2 == (undefined8 *)0x0) {
    puVar2 = (undefined8 *)0x0;
  }
  else {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = std::_Ref_count_obj<spdlog::details::thread_pool>::vftable;
    puVar1 = puVar2 + 2;
    if (puVar1 != (undefined8 *)0x0) {
      FUN_1801528f0(puVar1,*param_2,*param_3,param_4,uVar3,uVar4,puVar1);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar2 + 2,puVar2,param_4,1);
  return param_1;
}

