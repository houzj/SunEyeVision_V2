// rea decompile_all
// name: CHKR_FactoryCommunicationPCIEMq::HKR_CreateCommunicaton
// address: 0x180007620
// body: available
// range: 0x180007620-0x18000776e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual class CHKR_CommunicationBase * __ptr64 __cdecl
   CHKR_FactoryCommunicationPCIEMq::HKR_CreateCommunicaton(int) __ptr64 */

CHKR_CommunicationBase * __thiscall
CHKR_FactoryCommunicationPCIEMq::HKR_CreateCommunicaton
          (CHKR_FactoryCommunicationPCIEMq *this,int param_1)

{
  CHKR_CommunicationPCIEMqPairS *this_00;
  CHKR_CommunicationPCIEMqPairC *this_01;
  CHKR_CommunicationPCIEMqRep *this_02;
  CHKR_CommunicationPCIEMqReq *this_03;
  CHKR_CommunicationPCIEMqPub *this_04;
  CHKR_CommunicationPCIEMqSub *this_05;
  CHKR_CommunicationBase *pCVar1;
  
                    /* 0x7620  233
                       ?HKR_CreateCommunicaton@CHKR_FactoryCommunicationPCIEMq@@UEAAPEAVCHKR_CommunicationBase@@H@Z
                        */
  pCVar1 = (CHKR_CommunicationBase *)0x0;
  switch(param_1) {
  case 0x24:
    this_00 = (CHKR_CommunicationPCIEMqPairS *)FUN_18000cd1c(0x20);
    if (this_00 != (CHKR_CommunicationPCIEMqPairS *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqPairS::CHKR_CommunicationPCIEMqPairS
                         (this_00,*(uint *)(this + 0xc));
    }
    break;
  case 0x25:
    this_01 = (CHKR_CommunicationPCIEMqPairC *)FUN_18000cd1c(0x20);
    if (this_01 != (CHKR_CommunicationPCIEMqPairC *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqPairC::CHKR_CommunicationPCIEMqPairC
                         (this_01,*(uint *)(this + 0xc));
    }
    break;
  case 0x26:
    this_02 = (CHKR_CommunicationPCIEMqRep *)FUN_18000cd1c(0x20);
    if (this_02 != (CHKR_CommunicationPCIEMqRep *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqRep::CHKR_CommunicationPCIEMqRep
                         (this_02,*(uint *)(this + 0xc));
    }
    break;
  case 0x27:
    this_03 = (CHKR_CommunicationPCIEMqReq *)FUN_18000cd1c(0x20);
    if (this_03 != (CHKR_CommunicationPCIEMqReq *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqReq::CHKR_CommunicationPCIEMqReq
                         (this_03,*(uint *)(this + 0xc));
    }
    break;
  case 0x28:
    this_04 = (CHKR_CommunicationPCIEMqPub *)FUN_18000cd1c(0x20);
    if (this_04 != (CHKR_CommunicationPCIEMqPub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqPub::CHKR_CommunicationPCIEMqPub
                         (this_04,*(uint *)(this + 0xc));
    }
    break;
  case 0x29:
    this_05 = (CHKR_CommunicationPCIEMqSub *)FUN_18000cd1c(0x20);
    if (this_05 != (CHKR_CommunicationPCIEMqSub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationPCIEMqSub::CHKR_CommunicationPCIEMqSub
                         (this_05,*(uint *)(this + 0xc));
    }
  }
  return pCVar1;
}

