
undefined8
FUN_18057e300(longlong param_1,ulonglong *param_2,undefined8 *param_3,undefined4 *param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  uint uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  
  if (((param_1 == 0) || (param_2 == (ulonglong *)0x0)) || (param_4 == (undefined4 *)0x0)) {
    return 0xe0000001;
  }
  uVar10 = 0;
  uVar11 = uVar10;
  do {
    uVar9 = *param_2 - uVar10;
    if (uVar9 < 0x40001) {
      func_0x000180746604(param_3,uVar10 + param_1,uVar9);
      if ((int)uVar9 != 0) goto code_r0x00018057e3dc;
    }
    else {
      lVar8 = 0x800;
      puVar6 = param_3;
      puVar7 = (undefined8 *)(uVar10 + param_1);
      do {
        uVar4 = puVar7[1];
        *puVar6 = *puVar7;
        puVar6[1] = uVar4;
        uVar4 = puVar7[3];
        puVar6[2] = puVar7[2];
        puVar6[3] = uVar4;
        uVar4 = puVar7[5];
        puVar6[4] = puVar7[4];
        puVar6[5] = uVar4;
        uVar4 = puVar7[7];
        puVar6[6] = puVar7[6];
        puVar6[7] = uVar4;
        uVar4 = puVar7[9];
        puVar6[8] = puVar7[8];
        puVar6[9] = uVar4;
        uVar4 = puVar7[0xb];
        puVar6[10] = puVar7[10];
        puVar6[0xb] = uVar4;
        uVar1 = *(undefined4 *)((longlong)puVar7 + 100);
        uVar2 = *(undefined4 *)(puVar7 + 0xd);
        uVar3 = *(undefined4 *)((longlong)puVar7 + 0x6c);
        *(undefined4 *)(puVar6 + 0xc) = *(undefined4 *)(puVar7 + 0xc);
        *(undefined4 *)((longlong)puVar6 + 100) = uVar1;
        *(undefined4 *)(puVar6 + 0xd) = uVar2;
        *(undefined4 *)((longlong)puVar6 + 0x6c) = uVar3;
        uVar4 = puVar7[0xf];
        puVar6[0xe] = puVar7[0xe];
        puVar6[0xf] = uVar4;
        lVar8 = lVar8 + -1;
        puVar6 = puVar6 + 0x10;
        puVar7 = puVar7 + 0x10;
      } while (lVar8 != 0);
      uVar9 = 0x40000;
code_r0x00018057e3dc:
      uVar5 = func_0x0001807399c0(uVar11,param_3,uVar9 & 0xffffffff);
      uVar11 = (ulonglong)uVar5;
    }
    uVar10 = uVar10 + (uVar9 & 0xffffffff);
    if ((*param_2 <= uVar10) || ((int)uVar9 == 0)) {
      *param_4 = (int)uVar11;
      return 0;
    }
  } while( true );
}

