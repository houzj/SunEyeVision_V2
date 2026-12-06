
void FUN_180601890(longlong param_1,longlong *param_2,longlong param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  char *pcVar3;
  byte *pbVar4;
  uint uVar5;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  
  *param_2 = *param_2 + 1;
  if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
    FUN_1805fdf10(param_3 + 0x20);
  }
  puVar1 = *(undefined8 **)(param_3 + 0x38);
  *(undefined8 **)(param_3 + 0x38) = puVar1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    puVar1[1] = 0;
    *(undefined2 *)((longlong)puVar1 + 0xe) = 4;
  }
  pbVar4 = (byte *)*param_2;
  while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0))) {
    pbVar4 = pbVar4 + 1;
  }
  uStack_48 = SUB84(pbVar4,0);
  uStack_44 = (undefined4)((ulonglong)pbVar4 >> 0x20);
  uStack_40 = (undefined4)param_2[1];
  uStack_3c = (undefined4)((ulonglong)param_2[1] >> 0x20);
  *(undefined4 *)param_2 = uStack_48;
  *(undefined4 *)((longlong)param_2 + 4) = uStack_44;
  *(undefined4 *)(param_2 + 1) = uStack_40;
  *(undefined4 *)((longlong)param_2 + 0xc) = uStack_3c;
  if (*(int *)(param_1 + 0x30) == 0) {
    if (*(char *)*param_2 == ']') {
      *param_2 = (longlong)((char *)*param_2 + 1);
      lVar2 = *(longlong *)(param_3 + 0x38);
      *(undefined2 *)(lVar2 + -2) = 4;
      *(ulonglong *)(lVar2 + -8) = *(ulonglong *)(lVar2 + -8) & 0xffff000000000000;
      *(undefined8 *)(lVar2 + -0x10) = 0;
    }
    else {
      uVar5 = 0;
      func_0x000180601050(param_1,param_2,param_3);
      if (*(int *)(param_1 + 0x30) == 0) {
        while( true ) {
          pbVar4 = (byte *)*param_2;
          uVar5 = uVar5 + 1;
          while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0)))
          {
            pbVar4 = pbVar4 + 1;
          }
          uStack_48 = SUB84(pbVar4,0);
          uStack_44 = (undefined4)((ulonglong)pbVar4 >> 0x20);
          uStack_40 = (undefined4)param_2[1];
          uStack_3c = (undefined4)((ulonglong)param_2[1] >> 0x20);
          *(undefined4 *)param_2 = uStack_48;
          *(undefined4 *)((longlong)param_2 + 4) = uStack_44;
          *(undefined4 *)(param_2 + 1) = uStack_40;
          *(undefined4 *)((longlong)param_2 + 0xc) = uStack_3c;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          pcVar3 = (char *)*param_2;
          if (*pcVar3 == ',') {
            *param_2 = (longlong)(pcVar3 + 1);
            pbVar4 = (byte *)*param_2;
            while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0)
                   )) {
              pbVar4 = pbVar4 + 1;
            }
            uStack_30 = SUB84(pbVar4,0);
            uStack_2c = (undefined4)((ulonglong)pbVar4 >> 0x20);
            uStack_28 = (undefined4)param_2[1];
            uStack_24 = (undefined4)((ulonglong)param_2[1] >> 0x20);
            *(undefined4 *)param_2 = uStack_30;
            *(undefined4 *)((longlong)param_2 + 4) = uStack_2c;
            *(undefined4 *)(param_2 + 1) = uStack_28;
            *(undefined4 *)((longlong)param_2 + 0xc) = uStack_24;
          }
          else {
            if (*pcVar3 == ']') {
              *param_2 = *param_2 + 1;
              *(longlong *)(param_3 + 0x38) =
                   *(longlong *)(param_3 + 0x38) + (ulonglong)uVar5 * -0x10;
              FUN_1805fda50(*(longlong *)(param_3 + 0x38) + -0x10,*(undefined8 *)(param_3 + 0x38),
                            uVar5,*(undefined8 *)(param_3 + 0x10));
              return;
            }
            lVar2 = param_2[1];
            *(undefined4 *)(param_1 + 0x30) = 7;
            *(longlong *)(param_1 + 0x38) = (longlong)pcVar3 - lVar2;
          }
          if (*(int *)(param_1 + 0x30) != 0) break;
          func_0x000180601050(param_1,param_2,param_3);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
        }
        return;
      }
    }
  }
  return;
}

