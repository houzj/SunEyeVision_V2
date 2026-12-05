
ulonglong FUN_1805920a0(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,
                       undefined8 param_4)

{
  char cVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  puVar5 = param_3;
  if (0xf < (ulonglong)param_3[3]) {
    puVar5 = (undefined8 *)*param_3;
  }
  uVar6 = (undefined4)((ulonglong)puVar5 >> 0x20);
  puVar5 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar5 = (undefined8 *)*param_2;
  }
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    FUN_18057a640();
    FUN_180745c88(&UNK_18075e4f0);
  }
  uVar2 = FUN_18057c050(0x180879400,puVar5,param_4);
  uVar4 = uVar2;
  if (((int)uVar2 != 0) && (cVar1 = FUN_18057a5b0(4), uVar4 = uVar2 & 0xffffffff, cVar1 != '\0')) {
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807cb920,&UNK_1807cb8b8,CONCAT44(uVar6,0x116),param_2,param_3,
                  (int)uVar2,uVar7);
  }
  return uVar4;
}

