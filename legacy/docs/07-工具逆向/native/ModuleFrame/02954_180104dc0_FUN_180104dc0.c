
void FUN_180104dc0(longlong param_1,byte *param_2,char param_3)

{
  int iVar1;
  byte *pbVar2;
  longlong lVar3;
  longlong lVar4;
  size_t sVar5;
  longlong lVar6;
  byte *pbVar7;
  
  if (*(char *)(param_1 + 0x88) == '\0') {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_2[lVar4] != 0);
    FUN_180104c60();
    return;
  }
  lVar4 = param_1 + 0xca;
  if (param_3 == '\0') {
    lVar4 = param_1 + 0x8a;
  }
  pbVar7 = param_2;
  if (*param_2 != 0) {
    do {
      if (((byte)(*pbVar7 - 1) < 0x3f) && (*(char *)((ulonglong)*pbVar7 + lVar4) != '\0')) {
        for (; param_2 < pbVar7; param_2 = param_2 + sVar5) {
          iVar1 = (int)((longlong)pbVar7 - (longlong)param_2);
          if (0x7fffffff < (ulonglong)((longlong)pbVar7 - (longlong)param_2)) {
            iVar1 = 0x7fffffff;
          }
          sVar5 = (size_t)iVar1;
          if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
            lVar6 = FUN_180106200(param_1 + 0x110,iVar1);
            memcpy((void *)(lVar6 + -1),param_2,sVar5);
            *(undefined1 *)(lVar6 + -1 + sVar5) = 0;
          }
          else {
            fwrite(param_2,1,sVar5,*(FILE **)(param_1 + 0x78));
          }
        }
        lVar6 = 0;
        pbVar2 = &DAT_18021ad5c;
        do {
          if (*pbVar2 == *pbVar7) {
            if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
              lVar3 = FUN_180106200(param_1 + 0x110,1);
              *(undefined2 *)(lVar3 + -1) = 0x26;
            }
            else {
              fputc(0x26,*(FILE **)(param_1 + 0x78));
            }
            FUN_180104c60(param_1,(&PTR_DAT_18021ad50)[lVar6 * 2],
                          (longlong)(int)(&DAT_18021ad58)[lVar6 * 4]);
            if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
              lVar6 = FUN_180106200(param_1 + 0x110,1);
              *(undefined2 *)(lVar6 + -1) = 0x3b;
            }
            else {
              fputc(0x3b,*(FILE **)(param_1 + 0x78));
            }
            break;
          }
          pbVar2 = pbVar2 + 0x10;
          lVar6 = lVar6 + 1;
        } while ((longlong)pbVar2 < 0x18021adac);
        param_2 = param_2 + 1;
      }
      pbVar7 = pbVar7 + 1;
    } while (*pbVar7 != 0);
    if (param_2 < pbVar7) {
      iVar1 = (int)((longlong)pbVar7 - (longlong)param_2);
      if (0x7fffffff < (ulonglong)((longlong)pbVar7 - (longlong)param_2)) {
        iVar1 = 0x7fffffff;
      }
      sVar5 = (size_t)iVar1;
      if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
        lVar4 = FUN_180106200(param_1 + 0x110,iVar1);
        memcpy((void *)(lVar4 + -1),param_2,sVar5);
        *(undefined1 *)(lVar4 + -1 + sVar5) = 0;
      }
      else {
        fwrite(param_2,1,sVar5,*(FILE **)(param_1 + 0x78));
      }
    }
  }
  return;
}

