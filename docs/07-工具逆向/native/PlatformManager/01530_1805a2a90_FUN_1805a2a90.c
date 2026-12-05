
void FUN_1805a2a90(longlong param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  puVar3 = param_3;
  for (; param_3 != param_4; param_3 = (undefined8 *)*param_3) {
    lVar1 = FUN_1805a2d50(param_1,param_2,*(undefined8 *)(param_2 + 8),param_3 + 2,puVar3,uVar4);
    lVar2 = *(longlong *)(param_1 + 8);
    if (lVar2 == 0x555555555555554) {
      lVar2 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    *(longlong *)(param_1 + 8) = lVar2 + 1;
    *(longlong *)(param_2 + 8) = lVar1;
    **(longlong **)(lVar1 + 8) = lVar1;
  }
  return;
}

