// rea decompile_all
// name: FUN_1800040e0
// address: 0x1800040e0
// body: available
// range: 0x1800040e0-0x18000422b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800040e0(longlong param_1)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  char cVar4;
  undefined8 uVar5;
  longlong *plVar6;
  bool bVar7;
  
  LOCK();
  piVar1 = (int *)(param_1 + 0x1b0);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  iVar3 = DAT_180874024;
  UNLOCK();
  if ((iVar2 == 0) && (*(char *)(param_1 + 0x108) != '\0')) {
    if (*(longlong *)(param_1 + 0xe0) == 0) {
      cVar4 = FUN_180002bf0(4);
      if (cVar4 != '\0') {
        plVar6 = (longlong *)(param_1 + 0x110);
        if (0xf < *(ulonglong *)(param_1 + 0x128)) {
          plVar6 = (longlong *)*plVar6;
        }
        uVar5 = FUN_180002910();
        FUN_180002af0(uVar5,4,
                      "[%s@%d] send heartbeat to server [%s] iocp is null,socketid[%d],this[%p] ",
                      "CMQCommBaseClient::SendHeartBeat",0x1a0,plVar6,
                      *(undefined8 *)(param_1 + 0x10),param_1);
      }
      return 0xffffffff;
    }
    LOCK();
    UNLOCK();
    bVar7 = DAT_180874024 == 0xfffe;
    DAT_180874024 = DAT_180874024 + 1;
    if (bVar7) {
      LOCK();
      DAT_180874024 = 1;
      UNLOCK();
    }
    htonl(0x686b726d);
    htonl(0x18);
    htons(9);
    htons((u_short)iVar3);
    cVar4 = FUN_180002bf0(0);
    if (cVar4 != '\0') {
      plVar6 = (longlong *)(param_1 + 0x110);
      if (0xf < *(ulonglong *)(param_1 + 0x128)) {
        plVar6 = (longlong *)*plVar6;
      }
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,0,"[%s@%d] send heartbeat to server [%s] succ,socketid[%d],this[%p] ",
                    "CMQCommBaseClient::SendHeartBeat",0x1b7,plVar6,*(undefined8 *)(param_1 + 0x10),
                    param_1);
    }
    return 0;
  }
  return 0;
}

