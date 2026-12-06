
void FUN_1801cc0d0(longlong *param_1,longlong *param_2,undefined1 param_3)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  int iVar7;
  longlong *plVar8;
  undefined1 local_res18 [16];
  
  if ((param_1 != param_2) && (plVar6 = param_1 + 1, plVar6 != param_2)) {
    lVar5 = (longlong)plVar6 - (longlong)param_1;
    local_res18[0] = param_3;
    do {
      lVar1 = *plVar6;
      cVar3 = FUN_1801ce2d0(local_res18,lVar1,*param_1);
      plVar8 = plVar6;
      if (cVar3 == '\0') {
        while( true ) {
          lVar2 = plVar8[-1];
          if (*(char *)(lVar1 + 0x44) == '\0') {
            lVar4 = lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x50) + 0x30);
            lVar4 = lVar4 / 0x12 + (lVar4 >> 0x3f);
            iVar7 = (int)(lVar4 >> 3) - (int)(lVar4 >> 0x3f);
          }
          else {
            if (*(longlong *)(lVar1 + 0x60) == 0) {
              lVar4 = *(longlong *)(*(longlong *)(lVar1 + 0x30) + 0x88);
            }
            else {
              lVar4 = *(longlong *)(*(longlong *)(lVar1 + 0x60) + 0x80);
            }
            iVar7 = (int)((lVar1 - lVar4) / 0x90);
          }
          if (*(char *)(lVar2 + 0x44) == '\0') {
            lVar4 = lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x50) + 0x30);
          }
          else if (*(longlong *)(lVar2 + 0x60) == 0) {
            lVar4 = lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x30) + 0x88);
          }
          else {
            lVar4 = lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x60) + 0x80);
          }
          if ((int)(lVar4 / 0x90) <= iVar7) break;
          *plVar8 = lVar2;
          plVar8 = plVar8 + -1;
        }
        *plVar8 = lVar1;
      }
      else {
        memmove(plVar6 + (1 - (lVar5 >> 3)),param_1,(lVar5 >> 3) * 8);
        *param_1 = lVar1;
      }
      plVar6 = plVar6 + 1;
      lVar5 = lVar5 + 8;
    } while (plVar6 != param_2);
  }
  return;
}

