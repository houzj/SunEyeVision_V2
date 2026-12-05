
void FUN_18002c130(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  longlong lVar4;
  ushort uVar5;
  longlong lVar6;
  
  uVar2 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar2);
  lVar1 = param_1[10];
  uVar3 = param_1[0xb] - param_1[10] >> 1;
  if (0 < (int)uVar3) {
    lVar6 = 0;
    uVar3 = uVar3 & 0xffffffff;
    do {
      uVar5 = *(ushort *)(lVar6 + lVar1);
      lVar4 = 0;
      do {
        lVar4 = lVar4 + 1;
        *(char *)(param_1[2] + lVar6 + -1 + lVar4) = (char)uVar5;
        uVar5 = uVar5 >> 8;
      } while (lVar4 < 2);
      lVar6 = lVar6 + 2;
      uVar3 = uVar3 - 1;
    } while (uVar3 != 0);
  }
  FUN_180026200(param_1,param_2);
  return;
}

