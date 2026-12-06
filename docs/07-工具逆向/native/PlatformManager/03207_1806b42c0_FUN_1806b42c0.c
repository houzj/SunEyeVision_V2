
undefined8 FUN_1806b42c0(undefined8 *param_1,longlong param_2,longlong *param_3,undefined8 *param_4)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 **ppuVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  longlong *plVar12;
  undefined *puVar13;
  undefined8 *puStackX_8;
  undefined8 *puStackX_10;
  undefined4 uVar14;
  undefined4 uVar15;
  undefined8 *puStack_38;
  undefined8 *puStack_30;
  
  puStackX_8 = param_1;
  plVar12 = (longlong *)0x0;
  if (*(longlong *)(param_2 + 0x28) != 0) {
    plVar12 = (longlong *)(*(longlong *)(param_2 + 0x28) + 8);
  }
  do {
    while( true ) {
      plVar6 = (longlong *)(*(longlong *)(param_2 + 0x28) + 8);
      if (*(longlong *)(param_2 + 0x28) == 0) {
        plVar6 = (longlong *)0x0;
      }
      if (plVar12 == plVar6 + *(int *)(param_2 + 0x20)) {
        return 0;
      }
      lVar2 = *plVar12;
      if ((*(uint *)(lVar2 + 0x10) >> 2 & 1) != 0) break;
      cVar4 = FUN_18057a5b0(3);
      if (cVar4 != '\0') {
        uVar15 = *(undefined4 *)(*plVar12 + 0x18);
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        puVar13 = &UNK_1807ed308;
        uVar11 = 3;
        uVar14 = 0x394;
        uVar7 = 0x180879360;
code_r0x0001806b4518:
        FUN_18057a4b0(uVar7,uVar11,puVar13,&UNK_1807ed330,uVar14,uVar15);
      }
code_r0x0001806b4524:
      plVar12 = plVar12 + 1;
    }
    if (*(int *)(lVar2 + 0x1c) == 100) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807ed548,&UNK_1807ed330,0x39a);
      }
      return 0xe0000302;
    }
    iVar1 = *(int *)(lVar2 + 0x18);
    if (*(int *)(lVar2 + 0x1c) == 1) {
      puVar3 = (undefined8 *)*param_3;
      cVar4 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar10 = puVar3;
      puVar8 = (undefined8 *)puVar3[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar8 + 4) < iVar1) {
          puVar5 = (undefined8 *)puVar8[2];
          puVar8 = puVar10;
        }
        else {
          puVar5 = (undefined8 *)*puVar8;
        }
        puVar10 = puVar8;
        puVar8 = puVar5;
        cVar4 = *(char *)((longlong)puVar5 + 0x19);
      }
      if ((puVar10 == puVar3) || (iVar1 < *(int *)(puVar10 + 4))) {
        puStackX_10 = puVar3;
        ppuVar9 = &puStackX_10;
      }
      else {
        puStackX_8 = puVar10;
        ppuVar9 = &puStackX_8;
      }
      puVar10 = *ppuVar9;
      if ((puVar10 == puVar3) || (puVar10[5] == 0)) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar15 = *(undefined4 *)(*plVar12 + 0x18);
          uVar7 = FUN_18057a310();
          uVar14 = 0x3a2;
          puVar13 = &UNK_1807ce940;
code_r0x0001806b4510:
          uVar11 = 4;
          goto code_r0x0001806b4518;
        }
        goto code_r0x0001806b4524;
      }
    }
    else {
      puVar3 = (undefined8 *)*param_4;
      cVar4 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar10 = puVar3;
      puVar8 = (undefined8 *)puVar3[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar8 + 4) < iVar1) {
          puVar5 = (undefined8 *)puVar8[2];
          puVar8 = puVar10;
        }
        else {
          puVar5 = (undefined8 *)*puVar8;
        }
        puVar10 = puVar8;
        puVar8 = puVar5;
        cVar4 = *(char *)((longlong)puVar5 + 0x19);
      }
      if ((puVar10 == puVar3) || (iVar1 < *(int *)(puVar10 + 4))) {
        puStack_30 = puVar3;
        ppuVar9 = &puStack_30;
      }
      else {
        puStack_38 = puVar10;
        ppuVar9 = &puStack_38;
      }
      puVar10 = *ppuVar9;
      if ((puVar10 == puVar3) || (puVar10[5] == 0)) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar15 = *(undefined4 *)(*plVar12 + 0x18);
          uVar7 = FUN_18057a310();
          uVar14 = 0x3ac;
          puVar13 = &UNK_1807cd220;
          goto code_r0x0001806b4510;
        }
        goto code_r0x0001806b4524;
      }
    }
    *(uint *)(lVar2 + 0x10) = *(uint *)(lVar2 + 0x10) & 0xfffffffb;
    uVar7 = *(undefined8 *)(lVar2 + 0x20);
    *(undefined8 *)(lVar2 + 0x20) = 0;
    FUN_1806b7120(puVar10[5],uVar7);
    plVar12 = plVar12 + 1;
  } while( true );
}

