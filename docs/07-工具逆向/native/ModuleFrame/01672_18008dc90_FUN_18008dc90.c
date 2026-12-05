
undefined8 *
FUN_18008dc90(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x58498);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::_Ref_count_obj<PARAM_VALUE_INFO_LIST>::vftable;
    if (puVar1 + 2 != (undefined8 *)0x0) {
      memset(puVar1 + 2,0,0x58484);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar1 + 2,puVar1,param_4,1,uVar2);
  return param_1;
}

