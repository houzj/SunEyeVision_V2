
void FUN_1800d10f0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  undefined1 local_18 [16];
  
  while( true ) {
    if (param_2 == param_3) {
      return;
    }
    lVar1 = *(longlong *)*param_1;
    lVar3 = FUN_1800d3320(param_1,lVar1,*(undefined8 *)(lVar1 + 8),param_2 + 2);
    if (param_1[1] == 0x555555555555554) break;
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
    FUN_1800d2e50(param_1,local_18,*(longlong *)*param_1 + 0x10);
    param_2 = (undefined8 *)*param_2;
  }
  std::_Xlength_error("list<T> too long");
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

