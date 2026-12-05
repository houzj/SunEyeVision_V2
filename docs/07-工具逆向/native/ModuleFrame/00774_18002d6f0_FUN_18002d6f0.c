
void FUN_18002d6f0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  if (*(longlong *)(param_1 + 0xe0) != 0) {
    FUN_180022780();
  }
  if (*(longlong *)(param_1 + 0x688) != 0) {
    FUN_180038d90(*(longlong *)(param_1 + 0x688),*(undefined8 *)(param_1 + 0x690),param_3,param_4,
                  uVar3);
    operator_delete(*(void **)(param_1 + 0x688));
    *(undefined8 *)(param_1 + 0x688) = 0;
    *(undefined8 *)(param_1 + 0x690) = 0;
    *(undefined8 *)(param_1 + 0x698) = 0;
  }
  lVar2 = *(longlong *)(param_1 + 0x670);
  if (lVar2 != 0) {
    lVar1 = *(longlong *)(param_1 + 0x678);
    for (; lVar2 != lVar1; lVar2 = lVar2 + 0x220) {
      FUN_18002e220(lVar2);
    }
    operator_delete(*(void **)(param_1 + 0x670));
    *(undefined8 *)(param_1 + 0x670) = 0;
    *(undefined8 *)(param_1 + 0x678) = 0;
    *(undefined8 *)(param_1 + 0x680) = 0;
  }
  FUN_18002d4b0(param_1 + 1000);
  FUN_180022410(param_1);
  return;
}

