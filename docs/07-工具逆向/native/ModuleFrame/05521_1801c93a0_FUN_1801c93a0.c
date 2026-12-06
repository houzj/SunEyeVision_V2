
longlong * FUN_1801c93a0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *local_res8;
  undefined8 local_res18 [2];
  longlong *local_18 [2];
  
  FUN_1801ca8d0(param_1,&local_res8,param_2);
  if (local_res8 == (longlong *)*param_1) {
    lVar1 = *(longlong *)*param_1;
    local_res18[0] = param_2;
    lVar3 = FUN_1801c8b60(param_1,lVar1,*(undefined8 *)(lVar1 + 8),&DAT_1802b18f1,local_res18,
                          &local_res8);
    if (param_1[1] == 0x7fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      pcVar2 = (code *)swi(3);
      plVar4 = (longlong *)(*pcVar2)();
      return plVar4;
    }
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
    FUN_1801c8ba0(param_1,local_18,*(longlong *)*param_1 + 0x10);
    local_res8 = local_18[0];
  }
  return local_res8 + 3;
}

