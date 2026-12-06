
undefined8 *
FUN_1806af4a0(undefined8 param_1,undefined8 param_2,ulonglong param_3,undefined8 param_4)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  undefined8 *puVar4;
  char *pcVar5;
  longlong lVar6;
  
  pcVar3 = (char *)FUN_1806ae940(param_2,param_3 & 0xffffffff,param_3,param_4,0xfffffffffffffffe);
  if ((((pcVar3 == (char *)0x0) || (*pcVar3 != '<')) ||
      (pcVar3 = (char *)FUN_1806ae940(pcVar3,param_3 & 0xffffffff), pcVar3 == (char *)0x0)) ||
     (*pcVar3 == '\0')) {
    return (undefined8 *)0x0;
  }
  cVar1 = FUN_1806aece0(pcVar3,&UNK_1807ecce0,1,param_3 & 0xffffffff);
  if (cVar1 == '\0') {
    pcVar5 = "<!--";
    cVar1 = *pcVar3;
    if (cVar1 != '\0') {
      do {
        if (*pcVar5 == '\0') goto code_r0x0001806af5aa;
      } while (((pcVar3 + -0x1807ecabc)[(longlong)pcVar5] == *pcVar5) &&
              (pcVar5 = pcVar5 + 1, (pcVar3 + -0x1807ecabc)[(longlong)pcVar5] != '\0'));
      if (*pcVar5 == '\0') {
code_r0x0001806af5aa:
        puVar4 = (undefined8 *)__2_YAPEAX_K_Z();
        if (puVar4 != (undefined8 *)0x0) {
          puVar4[1] = 0xffffffffffffffff;
          puVar4[2] = 0;
          puVar4[7] = 0x180879250;
          puVar4[3] = 0;
          *(undefined4 *)(puVar4 + 4) = 2;
          puVar4[5] = 0;
          puVar4[6] = 0;
          puVar4[8] = 0;
          puVar4[9] = 0;
          *puVar4 = &UNK_1807ec630;
          goto code_r0x0001806af724;
        }
        goto code_r0x0001806af6da;
      }
    }
    pcVar5 = "<![CDATA[";
    if (cVar1 != '\0') {
      do {
        if (*pcVar5 == '\0') goto code_r0x0001806af62d;
      } while (((pcVar3 + -0x1807ecac8)[(longlong)pcVar5] == *pcVar5) &&
              (pcVar5 = pcVar5 + 1, (pcVar3 + -0x1807ecac8)[(longlong)pcVar5] != '\0'));
      if (*pcVar5 == '\0') {
code_r0x0001806af62d:
        lVar6 = __2_YAPEAX_K_Z();
        if (lVar6 == 0) {
          puVar4 = (undefined8 *)0x0;
        }
        else {
          puVar4 = (undefined8 *)FUN_1806abdb0(lVar6);
        }
        *(undefined1 *)(puVar4 + 10) = 1;
        goto code_r0x0001806af724;
      }
    }
    pcVar5 = "<!";
    if (cVar1 == '\0') {
code_r0x0001806af6df:
      if (((0x7e < (byte)pcVar3[1]) || (iVar2 = isalpha(pcVar3[1]), iVar2 != 0)) ||
         (pcVar3[1] == '_')) {
        lVar6 = __2_YAPEAX_K_Z();
        if (lVar6 == 0) {
          puVar4 = (undefined8 *)0x0;
        }
        else {
          puVar4 = (undefined8 *)FUN_1806ac7e0(lVar6,&UNK_1807c90ad);
        }
        goto code_r0x0001806af724;
      }
    }
    else {
      do {
        if (*pcVar5 == '\0') goto code_r0x0001806af68a;
      } while (((pcVar3 + -0x1807ecd2c)[(longlong)pcVar5] == *pcVar5) &&
              (pcVar5 = pcVar5 + 1, (pcVar3 + -0x1807ecd2c)[(longlong)pcVar5] != '\0'));
      if (*pcVar5 != '\0') goto code_r0x0001806af6df;
    }
code_r0x0001806af68a:
    puVar4 = (undefined8 *)__2_YAPEAX_K_Z();
    if (puVar4 != (undefined8 *)0x0) {
      puVar4[1] = 0xffffffffffffffff;
      puVar4[2] = 0;
      puVar4[7] = 0x180879250;
      puVar4[3] = 0;
      *(undefined4 *)(puVar4 + 4) = 3;
      puVar4[5] = 0;
      puVar4[6] = 0;
      puVar4[8] = 0;
      puVar4[9] = 0;
      *puVar4 = &UNK_1807ec6c0;
      goto code_r0x0001806af724;
    }
  }
  else {
    puVar4 = (undefined8 *)__2_YAPEAX_K_Z();
    if (puVar4 != (undefined8 *)0x0) {
      puVar4[1] = 0xffffffffffffffff;
      puVar4[2] = 0;
      puVar4[7] = 0x180879250;
      puVar4[3] = 0;
      *(undefined4 *)(puVar4 + 4) = 5;
      puVar4[5] = 0;
      puVar4[6] = 0;
      puVar4[8] = 0;
      puVar4[9] = 0;
      *puVar4 = &UNK_1807ec8b0;
      puVar4[10] = 0x180879250;
      puVar4[0xb] = 0x180879250;
      puVar4[0xc] = 0x180879250;
      goto code_r0x0001806af724;
    }
  }
code_r0x0001806af6da:
  puVar4 = (undefined8 *)0x0;
code_r0x0001806af724:
  if (puVar4 == (undefined8 *)0x0) {
    return (undefined8 *)0x0;
  }
  puVar4[3] = param_1;
  return puVar4;
}

