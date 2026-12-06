
undefined8 *
FUN_1806e2e20(longlong *param_1,undefined8 *param_2,longlong *param_3,longlong *param_4)

{
  byte *pbVar1;
  longlong *plVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  longlong *plVar5;
  int iVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  int iStackX_8;
  
  if ((param_3 == *(longlong **)*param_1) && (param_4 == (longlong *)*param_1)) {
    FUN_1806e27b0();
    *param_2 = *(undefined8 *)*param_1;
    return param_2;
  }
  while (param_3 != param_4) {
    plVar2 = (longlong *)*param_3;
    uVar8 = 0xcbf29ce484222325;
    uVar3 = 0xffffffffffffffff;
    do {
      uVar3 = uVar3 + 1;
    } while (*(char *)(param_3[2] + uVar3) != '\0');
    uVar7 = 0;
    if (uVar3 != 0) {
      do {
        pbVar1 = (byte *)(uVar7 + param_3[2]);
        uVar7 = uVar7 + 1;
        uVar8 = (uVar8 ^ *pbVar1) * 0x100000001b3;
      } while (uVar7 < uVar3);
    }
    uVar4 = ldiv(((uint)(uVar8 >> 0x20) ^ (uint)uVar8) & 0x7fffffff,0x1f31d);
    iStackX_8 = (int)uVar4;
    iVar6 = (int)((ulonglong)uVar4 >> 0x20) * 0x41a7 + iStackX_8 * -0xb14;
    if (iVar6 < 0) {
      iVar6 = iVar6 + 0x7fffffff;
    }
    uVar3 = (longlong)iVar6 & param_1[5];
    if ((ulonglong)param_1[6] <= uVar3) {
      uVar3 = uVar3 + (-1 - ((ulonglong)param_1[5] >> 1));
    }
    plVar5 = (longlong *)(param_1[2] + uVar3 * 0x10);
    if ((longlong *)plVar5[1] == param_3) {
      if ((longlong *)*plVar5 == param_3) {
        *plVar5 = *param_1;
        *(longlong *)(uVar3 * 0x10 + 8 + param_1[2]) = *param_1;
      }
      else {
        plVar5[1] = param_3[1];
      }
    }
    else if ((longlong *)*plVar5 == param_3) {
      *plVar5 = *param_3;
    }
    *(longlong *)param_3[1] = *param_3;
    *(longlong *)(*param_3 + 8) = param_3[1];
    param_1[1] = param_1[1] + -1;
    func_0x000180745cac(param_3);
    param_3 = plVar2;
  }
  *param_2 = param_3;
  return param_2;
}

