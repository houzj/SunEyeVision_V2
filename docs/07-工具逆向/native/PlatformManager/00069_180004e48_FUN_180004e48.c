
undefined8 FUN_180004e48(char *param_1,uint param_2,undefined1 *param_3,uint *param_4)

{
  undefined8 uVar1;
  undefined1 uVar2;
  uint uVar3;
  byte *pbVar4;
  longlong lVar5;
  ulonglong uVar6;
  byte bVar7;
  uint uVar8;
  uint auStack_28 [4];
  
  uVar1 = func_0x000180006608(param_2,auStack_28);
  if ((int)uVar1 == 0) {
    if (*param_4 < auStack_28[0]) {
      *param_4 = auStack_28[0];
      uVar1 = 6;
    }
    else {
      *param_3 = 3;
      lVar5 = 1;
      uVar3 = ((param_2 & 7) != 0) + 1 + (param_2 >> 3);
      uVar2 = (undefined1)uVar3;
      if (uVar3 < 0x80) {
        param_3[1] = uVar2;
        lVar5 = 2;
      }
      else if (uVar3 < 0x100) {
        param_3[1] = 0x81;
        lVar5 = 3;
        param_3[2] = uVar2;
      }
      else if (uVar3 < 0x10000) {
        param_3[1] = 0x82;
        lVar5 = 4;
        param_3[2] = (char)(uVar3 >> 8);
        param_3[3] = uVar2;
      }
      uVar3 = (int)lVar5 + 1;
      uVar6 = (ulonglong)uVar3;
      bVar7 = 0;
      uVar8 = 0;
      param_3[lVar5] = -(char)param_2 & 7;
      if (param_2 != 0) {
        pbVar4 = param_3 + (int)uVar3;
        do {
          bVar7 = bVar7 | (*param_1 != '\0') << (7U - (char)(uVar8 & 7) & 0x1f);
          if ((uVar8 & 7) == 7) {
            *pbVar4 = bVar7;
            uVar6 = (ulonglong)((int)uVar6 + 1);
            pbVar4 = pbVar4 + 1;
            bVar7 = 0;
          }
          uVar8 = uVar8 + 1;
          param_1 = param_1 + 1;
        } while (uVar8 < param_2);
      }
      if ((param_2 & 7) != 0) {
        param_3[uVar6] = bVar7;
        uVar6 = (ulonglong)((int)uVar6 + 1);
      }
      *param_4 = (uint)uVar6;
      uVar1 = 0;
    }
  }
  return uVar1;
}

