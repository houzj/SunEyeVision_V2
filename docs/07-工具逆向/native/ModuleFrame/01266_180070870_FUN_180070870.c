
undefined8 *
FUN_180070870(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x50);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::
              _Ref_count_obj<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>
              ::vftable;
    if (puVar1 != (undefined8 *)0xfffffffffffffff0) {
      FUN_1800734e0();
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar1 + 2,puVar1,param_4,1,uVar2);
  return param_1;
}

