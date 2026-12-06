
longlong FUN_1800f0e80(longlong *param_1,longlong *param_2)

{
  longlong *plVar1;
  code *pcVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *local_res8;
  longlong **pplVar5;
  longlong *local_18 [2];
  
  FUN_18009ac40(param_1,&local_res8,param_2);
  plVar1 = (longlong *)*param_1;
  if (local_res8 == plVar1) {
    lVar4 = *plVar1;
    pplVar5 = &local_res8;
    local_res8 = param_2;
    lVar3 = FUN_1800f3a00(plVar1,lVar4,*(undefined8 *)(lVar4 + 8));
    if (param_1[1] == 0xaaaaaaaaaaaaaa9) {
      std::_Xlength_error("list<T> too long");
      pcVar2 = (code *)swi(3);
      lVar4 = (*pcVar2)();
      return lVar4;
    }
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar4 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
    FUN_1800f2110(param_1,local_18,*(longlong *)*param_1 + 0x10,*(longlong *)*param_1,pplVar5);
    local_res8 = local_18[0];
  }
  return (longlong)local_res8 + 0x14;
}

