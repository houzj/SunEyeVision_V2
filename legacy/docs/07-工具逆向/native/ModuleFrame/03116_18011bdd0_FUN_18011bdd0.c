
undefined8 *
FUN_18011bdd0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  puVar2 = operator_new(0x20);
  puVar4 = (undefined8 *)0x0;
  if (puVar2 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = std::
              _Ref_count_obj<std::list<std::pair<eModulesRelationType,int>,std::allocator<std::pair<eModulesRelationType,int>_>_>_>
              ::vftable;
    puVar1 = puVar2 + 2;
    puVar4 = puVar2;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = 0;
      puVar2[3] = 0;
      uVar3 = FUN_180082170();
      *puVar1 = uVar3;
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar4 + 2,puVar4,param_4,1,uVar5);
  return param_1;
}

