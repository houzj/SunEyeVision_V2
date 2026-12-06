// rea decompile_all
// name: FUN_18002df00
// address: 0x18002df00
// body: available
// range: 0x18002df00-0x18002e109 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18002df00(u_long *param_1,longlong param_2)

{
  undefined2 uVar1;
  char cVar2;
  u_short uVar3;
  u_long uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar8;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar4 = ntohl(*param_1);
  *param_1 = uVar4;
  uVar4 = ntohl(param_1[3]);
  param_1[3] = uVar4;
  uVar3 = ntohs((u_short)param_1[4]);
  *(u_short *)(param_1 + 4) = uVar3;
  uVar3 = ntohs(*(u_short *)((longlong)param_1 + 0x12));
  *(u_short *)((longlong)param_1 + 0x12) = uVar3;
  uVar4 = ntohl(param_1[1]);
  param_1[1] = uVar4;
  uVar4 = ntohl(param_1[2]);
  param_1[2] = uVar4;
  uVar3 = ntohs(*(u_short *)((longlong)param_1 + 0x16));
  *(u_short *)((longlong)param_1 + 0x16) = uVar3;
  *(undefined1 *)((longlong)param_1 + 0x32) = 0;
  cVar2 = FUN_180002bf0(1);
  if (cVar2 != '\0') {
    uVar1 = *(undefined2 *)((longlong)param_1 + 0x12);
    uVar5 = FUN_180002910();
    uVar7 = CONCAT44(uVar8,param_1[3]);
    FUN_180002af0(uVar5,1,"[%s@%d] ---struRecvBuf.struHeaderInfo.dwDataLen [%d],SeqNo[%d]",
                  "NeedRecvBodyAfterRecvHeader",0x7a,uVar7,uVar1);
    uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
  }
  if (*param_1 == 0x686b726d) {
    uVar4 = param_1[3];
    if (uVar4 - param_1[0xb] == param_1[9]) {
      return 0;
    }
    if (*(char *)((longlong)param_1 + 0x31) != '\0') {
      uVar5 = FUN_180005ca0();
      lVar6 = FUN_18002cc70(uVar5,uVar4 - 0x18,param_1 + 8);
      *(longlong *)(param_1 + 6) = lVar6;
      if ((lVar6 == 0) || (param_1[8] == 0)) {
        cVar2 = FUN_180002bf0(4);
        if (cVar2 != '\0') {
          uVar5 = *(undefined8 *)(param_2 + 0x40);
          uVar7 = FUN_180002910();
          FUN_180002af0(uVar7,4,"[%s@%d] Get Buffer for Recv Data failed,Socket ID[%d]",
                        "NeedRecvBodyAfterRecvHeader",0x94,uVar5);
        }
        goto LAB_18002e0f2;
      }
      cVar2 = FUN_180002bf0(1);
      if (cVar2 != '\0') {
        uVar4 = param_1[3];
        uVar5 = FUN_180002910();
        FUN_180002af0(uVar5,1,"[%s@%d] pBuff=[%p]----,want get Data len[%d],real get buff len[%d]",
                      "NeedRecvBodyAfterRecvHeader",0x97,*(undefined8 *)(param_1 + 6),uVar4 - 0x18,
                      param_1[8]);
      }
    }
    uVar5 = 1;
  }
  else {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar1 = *(undefined2 *)((longlong)param_1 + 0x12);
      uVar4 = param_1[4];
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,
                    "[%s@%d] Recv data is error package!!!,start sign[%0#x]-[%0#x]-[%0#x]-[%0#x]",
                    "NeedRecvBodyAfterRecvHeader",0x7e,CONCAT44(uVar8,*param_1),param_1[3],
                    (short)uVar4,uVar1);
    }
LAB_18002e0f2:
    uVar5 = 0xffffffff;
  }
  return uVar5;
}

