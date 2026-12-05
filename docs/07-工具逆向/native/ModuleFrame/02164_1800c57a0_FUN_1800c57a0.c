
longlong * FUN_1800c57a0(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *local_res8;
  longlong **pplVar5;
  longlong *local_18 [2];
  
  FUN_1800c5cb0(param_1,&local_res8,param_2);
  plVar4 = (longlong *)*param_1;
  if (local_res8 == plVar4) {
    lVar1 = *plVar4;
    pplVar5 = &local_res8;
    local_res8 = param_2;
    lVar3 = FUN_1800c9080(plVar4,lVar1,*(undefined8 *)(lVar1 + 8));
    if (param_1[1] == 0x333333333333332) {
      std::_Xlength_error("list<T> too long");
      pcVar2 = (code *)swi(3);
      plVar4 = (longlong *)(*pcVar2)();
      return plVar4;
    }
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
    FUN_1800c7310(param_1,local_18,*(longlong *)*param_1 + 0x10,*(longlong *)*param_1,pplVar5);
    local_res8 = local_18[0];
  }
  return local_res8 + 6;
}

