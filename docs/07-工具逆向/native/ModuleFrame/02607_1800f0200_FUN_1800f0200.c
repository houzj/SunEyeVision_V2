
ulonglong FUN_1800f0200(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  code *pcVar4;
  longlong lVar5;
  ulonglong uVar6;
  uint uVar7;
  longlong *local_res8;
  longlong local_res10;
  longlong **pplVar8;
  longlong *local_18 [2];
  
  uVar7 = DAT_1802a6688;
  plVar1 = (longlong *)(param_1 + 0x148);
  local_res10._0_4_ = param_2;
  FUN_18009ac40(plVar1,&local_res8,&local_res10);
  if (local_res8 != (longlong *)*plVar1) {
    FUN_18009ac40(plVar1,&local_res8,&local_res10);
    plVar2 = (longlong *)*plVar1;
    if (local_res8 == plVar2) {
      lVar3 = *plVar2;
      local_res8 = &local_res10;
      pplVar8 = &local_res8;
      lVar5 = FUN_1800f3a00(plVar2,lVar3,*(undefined8 *)(lVar3 + 8));
      if (*(longlong *)(param_1 + 0x150) == 0xaaaaaaaaaaaaaa9) {
        std::_Xlength_error("list<T> too long");
        pcVar4 = (code *)swi(3);
        uVar6 = (*pcVar4)();
        return uVar6;
      }
      *(longlong *)(param_1 + 0x150) = *(longlong *)(param_1 + 0x150) + 1;
      *(longlong *)(lVar3 + 8) = lVar5;
      **(longlong **)(lVar5 + 8) = lVar5;
      FUN_1800f2110(plVar1,local_18,*(longlong *)*plVar1 + 0x10,*(longlong *)*plVar1,pplVar8);
      local_res8 = local_18[0];
    }
    uVar7 = *(uint *)((longlong)local_res8 + 0x14);
  }
  return (ulonglong)uVar7;
}

