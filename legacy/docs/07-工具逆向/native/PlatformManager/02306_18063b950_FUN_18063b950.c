
undefined8 FUN_18063b950(longlong *param_1,byte *param_2,uint param_3)

{
  byte bVar1;
  char cVar2;
  undefined1 *puVar3;
  byte *pbVar4;
  char *pcVar5;
  undefined1 *puVar6;
  ulonglong uVar7;
  
  if (*(longlong *)(*param_1 + 0x20) - *(longlong *)(*param_1 + 0x18) <
      (longlong)(ulonglong)(param_3 * 6 + 2)) {
    FUN_1805fbdb0();
  }
  puVar3 = *(undefined1 **)(*param_1 + 0x18);
  *(undefined1 **)(*param_1 + 0x18) = puVar3 + 1;
  *puVar3 = 0x22;
  if ((ulonglong)param_3 != 0) {
    uVar7 = 0;
    do {
      bVar1 = *param_2;
      param_2 = param_2 + 1;
      pbVar4 = *(byte **)(*param_1 + 0x18);
      cVar2 = (&UNK_1807e3990)[bVar1];
      uVar7 = uVar7 + 1;
      *(byte **)(*param_1 + 0x18) = pbVar4 + 1;
      if (cVar2 == '\0') {
        *pbVar4 = bVar1;
      }
      else {
        *pbVar4 = 0x5c;
        pcVar5 = *(char **)(*param_1 + 0x18);
        *(char **)(*param_1 + 0x18) = pcVar5 + 1;
        *pcVar5 = cVar2;
        if (cVar2 == 'u') {
          puVar3 = *(undefined1 **)(*param_1 + 0x18);
          *(undefined1 **)(*param_1 + 0x18) = puVar3 + 1;
          *puVar3 = 0x30;
          puVar3 = *(undefined1 **)(*param_1 + 0x18);
          *(undefined1 **)(*param_1 + 0x18) = puVar3 + 1;
          *puVar3 = 0x30;
          puVar3 = *(undefined1 **)(*param_1 + 0x18);
          *(undefined1 **)(*param_1 + 0x18) = puVar3 + 1;
          *puVar3 = (&UNK_1807e3890)[bVar1 >> 4];
          puVar3 = *(undefined1 **)(*param_1 + 0x18);
          *(undefined1 **)(*param_1 + 0x18) = puVar3 + 1;
          *puVar3 = (&UNK_1807e3890)[bVar1 & 0xf];
        }
      }
    } while (uVar7 < param_3);
  }
  puVar6 = *(undefined1 **)(*param_1 + 0x18);
  puVar3 = puVar6 + 1;
  *(undefined1 **)(*param_1 + 0x18) = puVar3;
  *puVar6 = 0x22;
  return CONCAT71((int7)((ulonglong)puVar3 >> 8),1);
}

