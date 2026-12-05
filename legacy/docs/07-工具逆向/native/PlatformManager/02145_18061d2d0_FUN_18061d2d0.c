
undefined8 FUN_18061d2d0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  char cVar7;
  char *pcVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong lStackX_8;
  
  lVar1 = param_1 + 0x1b0;
  lStackX_8 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x1d8);
  puVar4 = (undefined8 *)*puVar3;
  do {
    if (puVar4 == puVar3) {
      uVar9 = 0;
code_r0x00018061d466:
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      return uVar9;
    }
    pcVar8 = (char *)((longlong)puVar4 + 0x8c);
    lVar10 = param_2 - (longlong)pcVar8;
    do {
      cVar7 = *pcVar8;
      cVar2 = pcVar8[lVar10];
      if (cVar7 != cVar2) break;
      pcVar8 = pcVar8 + 1;
    } while (cVar2 != '\0');
    if (cVar7 == cVar2) {
      cVar7 = FUN_18057a5b0(2);
      if (cVar7 != '\0') {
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807df838,&UNK_1807df868,0xcfb,param_2);
      }
      FUN_180639080((longlong *)(param_1 + 0x1d8),&lStackX_8,puVar4);
      uVar9 = 1;
      goto code_r0x00018061d466;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar5 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar7 = *(char *)((longlong)*puVar5 + 0x19);
        puVar4 = puVar5;
        puVar5 = (undefined8 *)*puVar5;
        while (cVar7 == '\0') {
          cVar7 = *(char *)((longlong)*puVar5 + 0x19);
          puVar4 = puVar5;
          puVar5 = (undefined8 *)*puVar5;
        }
      }
      else {
        cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar6 = (undefined8 *)puVar4[1];
        puVar5 = puVar4;
        while ((puVar4 = puVar6, cVar7 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
          cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar6 = (undefined8 *)puVar4[1];
          puVar5 = puVar4;
        }
      }
    }
  } while( true );
}

