
void FUN_180601600(longlong param_1,longlong *param_2,longlong param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  char *pcVar3;
  byte *pbVar4;
  uint uVar5;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  
  *param_2 = *param_2 + 1;
  if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
    FUN_1805fdf10(param_3 + 0x20);
  }
  puVar1 = *(undefined8 **)(param_3 + 0x38);
  *(undefined8 **)(param_3 + 0x38) = puVar1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    puVar1[1] = 0;
    *(undefined2 *)((longlong)puVar1 + 0xe) = 3;
  }
  pbVar4 = (byte *)*param_2;
  while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0))) {
    pbVar4 = pbVar4 + 1;
  }
  uStack_68 = SUB84(pbVar4,0);
  uStack_64 = (undefined4)((ulonglong)pbVar4 >> 0x20);
  uStack_60 = (undefined4)param_2[1];
  uStack_5c = (undefined4)((ulonglong)param_2[1] >> 0x20);
  *(undefined4 *)param_2 = uStack_68;
  *(undefined4 *)((longlong)param_2 + 4) = uStack_64;
  *(undefined4 *)(param_2 + 1) = uStack_60;
  *(undefined4 *)((longlong)param_2 + 0xc) = uStack_5c;
  if (*(int *)(param_1 + 0x30) == 0) {
    if (*(char *)*param_2 == '}') {
      *param_2 = (longlong)((char *)*param_2 + 1);
      lVar2 = *(longlong *)(param_3 + 0x38);
      *(undefined2 *)(lVar2 + -2) = 3;
      *(ulonglong *)(lVar2 + -8) = *(ulonglong *)(lVar2 + -8) & 0xffff000000000000;
      *(undefined8 *)(lVar2 + -0x10) = 0;
    }
    else {
      uVar5 = 0;
      do {
        while( true ) {
          pcVar3 = (char *)*param_2;
          if (*pcVar3 != '\"') {
            lVar2 = param_2[1];
            *(undefined4 *)(param_1 + 0x30) = 4;
            *(longlong *)(param_1 + 0x38) = (longlong)pcVar3 - lVar2;
            if (*(int *)(param_1 + 0x30) != 0) {
              return;
            }
          }
          FUN_1806012d0(param_1,param_2,param_3,1);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          pbVar4 = (byte *)*param_2;
          while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0)))
          {
            pbVar4 = pbVar4 + 1;
          }
          *param_2 = (longlong)pbVar4;
          param_2[1] = param_2[1];
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          pcVar3 = (char *)*param_2;
          if (*pcVar3 == ':') {
            *param_2 = (longlong)(pcVar3 + 1);
          }
          else {
            lVar2 = param_2[1];
            *(undefined4 *)(param_1 + 0x30) = 5;
            *(longlong *)(param_1 + 0x38) = (longlong)pcVar3 - lVar2;
            if (*(int *)(param_1 + 0x30) != 0) {
              return;
            }
          }
          pbVar4 = (byte *)*param_2;
          while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0)))
          {
            pbVar4 = pbVar4 + 1;
          }
          uStack_50 = SUB84(pbVar4,0);
          uStack_4c = (undefined4)((ulonglong)pbVar4 >> 0x20);
          uStack_48 = (undefined4)param_2[1];
          uStack_44 = (undefined4)((ulonglong)param_2[1] >> 0x20);
          *(undefined4 *)param_2 = uStack_50;
          *(undefined4 *)((longlong)param_2 + 4) = uStack_4c;
          *(undefined4 *)(param_2 + 1) = uStack_48;
          *(undefined4 *)((longlong)param_2 + 0xc) = uStack_44;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          func_0x000180601050(param_1,param_2,param_3);
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          pbVar4 = (byte *)*param_2;
          while ((*pbVar4 < 0x21 && ((0x100002600U >> ((longlong)(char)*pbVar4 & 0x3fU) & 1) != 0)))
          {
            pbVar4 = pbVar4 + 1;
          }
          uStack_38 = SUB84(pbVar4,0);
          uStack_34 = (undefined4)((ulonglong)pbVar4 >> 0x20);
          uStack_30 = (undefined4)param_2[1];
          uStack_2c = (undefined4)((ulonglong)param_2[1] >> 0x20);
          *(undefined4 *)param_2 = uStack_38;
          *(undefined4 *)((longlong)param_2 + 4) = uStack_34;
          *(undefined4 *)(param_2 + 1) = uStack_30;
          *(undefined4 *)((longlong)param_2 + 0xc) = uStack_2c;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
          pcVar3 = (char *)*param_2;
          uVar5 = uVar5 + 1;
          if (*pcVar3 == ',') break;
          if (*pcVar3 == '}') {
            *param_2 = *param_2 + 1;
            *(longlong *)(param_3 + 0x38) = *(longlong *)(param_3 + 0x38) + (ulonglong)uVar5 * -0x20
            ;
            FUN_1805fdae0(*(longlong *)(param_3 + 0x38) + -0x10,*(undefined8 *)(param_3 + 0x38),
                          uVar5,*(undefined8 *)(param_3 + 0x10));
            return;
          }
          lVar2 = param_2[1];
          *(undefined4 *)(param_1 + 0x30) = 6;
          *(longlong *)(param_1 + 0x38) = (longlong)pcVar3 - lVar2;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
        }
        *param_2 = (longlong)(pcVar3 + 1);
        FUN_180601000(0x2c,param_2);
      } while (*(int *)(param_1 + 0x30) == 0);
    }
  }
  return;
}

