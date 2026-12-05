
undefined8 FUN_18009a120(longlong param_1,undefined4 param_2,char param_3)

{
  longlong *plVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *plVar6;
  byte bVar7;
  longlong *local_res8;
  longlong local_res10;
  longlong **pplVar8;
  longlong *local_28 [2];
  
  local_res10._0_4_ = param_2;
  FUN_18009ac40(param_1 + 0x18,&local_res8,&local_res10);
  if (local_res8 == *(longlong **)(param_1 + 0x18)) {
    return 0xe0000007;
  }
  FUN_18009ac40(param_1 + 0x18,&local_res8,&local_res10);
  plVar1 = *(longlong **)(param_1 + 0x18);
  if (local_res8 == plVar1) {
    lVar2 = *plVar1;
    local_res8 = &local_res10;
    pplVar8 = &local_res8;
    lVar4 = FUN_18009b420(plVar1,lVar2,*(undefined8 *)(lVar2 + 8));
    if (*(longlong *)(param_1 + 0x20) == 0x3fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      pcVar3 = (code *)swi(3);
      uVar5 = (*pcVar3)();
      return uVar5;
    }
    *(longlong *)(param_1 + 0x20) = *(longlong *)(param_1 + 0x20) + 1;
    *(longlong *)(lVar2 + 8) = lVar4;
    **(longlong **)(lVar4 + 8) = lVar4;
    FUN_18009b130(param_1 + 0x18,local_28,**(longlong **)(param_1 + 0x18) + 0x10,
                  **(longlong **)(param_1 + 0x18),pplVar8);
    local_res8 = local_28[0];
  }
  *(char *)(local_res8 + 3) = param_3;
  if (param_3 != '\0') {
    *(undefined1 *)(param_1 + 0x10) = 1;
    return 0;
  }
  *(undefined1 *)(param_1 + 0x10) = 0;
  plVar1 = *(longlong **)(param_1 + 0x18);
  plVar6 = (longlong *)*plVar1;
  if (plVar6 != plVar1) {
    bVar7 = 0;
    do {
      bVar7 = bVar7 | *(byte *)(plVar6 + 3);
      *(byte *)(param_1 + 0x10) = bVar7;
      plVar6 = (longlong *)*plVar6;
    } while (plVar6 != plVar1);
  }
  return 0;
}

