
void FUN_18059ef80(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  
  lVar1 = *param_1;
  lVar3 = FUN_1805a2b50(param_1,lVar1,*(undefined8 *)(lVar1 + 8),param_2);
  if (param_1[1] == 0xaaaaaaaaaaaaaa9) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  param_1[1] = param_1[1] + 1;
  *(longlong *)(lVar1 + 8) = lVar3;
  **(longlong **)(lVar3 + 8) = lVar3;
  return;
}

