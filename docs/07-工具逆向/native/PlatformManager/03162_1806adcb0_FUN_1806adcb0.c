
undefined8 * FUN_1806adcb0(undefined8 *param_1,longlong param_2)

{
  char cVar1;
  char cVar2;
  char *pcVar3;
  undefined8 *puVar4;
  longlong lVar5;
  
  puVar4 = (undefined8 *)param_1[7];
  do {
    if (puVar4 == param_1) {
      puVar4 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
      lVar5 = -1;
      if (puVar4 != (undefined8 *)0x0) {
        *(undefined4 *)((longlong)puVar4 + 0xc) = 0xffffffff;
        *(undefined4 *)(puVar4 + 1) = 0xffffffff;
        puVar4[2] = 0;
        *puVar4 = &UNK_1807ec7e0;
        puVar4[4] = 0x180879250;
        puVar4[5] = 0x180879250;
        puVar4[3] = 0;
        puVar4[7] = 0;
        puVar4[6] = 0;
      }
      puVar4[7] = param_1;
      puVar4[6] = param_1[6];
      *(undefined8 **)(param_1[6] + 0x38) = puVar4;
      param_1[6] = puVar4;
      do {
        lVar5 = lVar5 + 1;
      } while (*(char *)(param_2 + lVar5) != '\0');
      FUN_1806aba90(puVar4 + 4,param_2);
      return puVar4;
    }
    pcVar3 = (char *)(puVar4[4] + 0x10);
    lVar5 = param_2 - (longlong)pcVar3;
    do {
      cVar1 = *pcVar3;
      cVar2 = pcVar3[lVar5];
      if (cVar1 != cVar2) break;
      pcVar3 = pcVar3 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) {
      return puVar4;
    }
    puVar4 = (undefined8 *)puVar4[7];
  } while( true );
}

